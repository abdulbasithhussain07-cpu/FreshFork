# End-to-end smoke test for FreshFork (run with app listening on $BaseUrl)
$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"
$BaseUrl = "http://localhost:5080"
$pass = 0; $fail = 0

function Check($name, $cond, $extra = "") {
    if ($cond) { Write-Host "PASS  $name"; $script:pass++ }
    else { Write-Host "FAIL  $name $extra"; $script:fail++ }
}

# --- Public pages ---
$homeResp = Invoke-WebRequest "$BaseUrl/" -UseBasicParsing
Check "Home 200" ($homeResp.StatusCode -eq 200)
Check "Home has hero" ($homeResp.Content -match "Delivered")
Check "Home has categories" ($homeResp.Content -match "South Indian")
Check "Home has reviews" ($homeResp.Content -match "What Our Customers Say")

$menu = Invoke-WebRequest "$BaseUrl/Menu" -UseBasicParsing
Check "Menu 200" ($menu.StatusCode -eq 200)
$foodCards = ([regex]::Matches($menu.Content, 'name="foodItemId"')).Count
Check "Menu shows 74 items" ($foodCards -ge 74) "found=$foodCards"

$menuVeg = Invoke-WebRequest "$BaseUrl/Menu?veg=veg" -UseBasicParsing
$vegCards = ([regex]::Matches($menuVeg.Content, 'name="foodItemId"')).Count
Check "Veg filter reduces items" ($vegCards -lt $foodCards -and $vegCards -gt 0) "veg=$vegCards"

$menuSearch = Invoke-WebRequest "$BaseUrl/Menu?q=biriyani" -UseBasicParsing
Check "Search finds biriyani" ($menuSearch.Content -match "Hyderabadi Biriyani")

$menuCat = Invoke-WebRequest "$BaseUrl/Menu?categoryId=4" -UseBasicParsing
$catCards = ([regex]::Matches($menuCat.Content, 'name="foodItemId"')).Count
Check "Category filter (Biriyani=6)" ($catCards -eq 6) "found=$catCards"

# --- Images ---
foreach ($img in @("/images/foods/idli.jpg", "/images/foods/masala-dosa.jpg", "/images/foods/shawarma.png", "/images/foods/fallback.svg", "/images/hero.jpg")) {
    try {
        $r = Invoke-WebRequest "$BaseUrl$img" -UseBasicParsing -Method Head
        Check "Image $img" ($r.StatusCode -eq 200)
    } catch { Check "Image $img" $false $_.Exception.Message }
}

# --- Cart flow (with session cookies) ---
$session = $null
$r = Invoke-WebRequest "$BaseUrl/Menu" -UseBasicParsing -SessionVariable session
# find first "Add" form foodItemId
$m = [regex]::Match($r.Content, 'name="foodItemId" value="(\d+)"')
$foodId = $m.Groups[1].Value
Check "Found foodItemId on menu" ($foodId -ne "")

$r = Invoke-WebRequest "$BaseUrl/Cart/Add" -Method Post -Body @{ foodItemId = $foodId; quantity = 2 } -WebSession $session -UseBasicParsing -MaximumRedirection 5
Check "Add to cart redirects OK" ($r.StatusCode -eq 200)

$cart = Invoke-WebRequest "$BaseUrl/Cart" -UseBasicParsing -WebSession $session
Check "Cart page shows item" ($cart.Content -match 'ff-cart-item')

$cnt = Invoke-WebRequest "$BaseUrl/Cart/Count" -UseBasicParsing -WebSession $session | ConvertFrom-Json
Check "Cart count = 2" ($cnt.count -eq 2) "got=$($cnt.count)"

# add a second item
$menuForSecond = Invoke-WebRequest "$BaseUrl/Menu" -UseBasicParsing
$m2 = [regex]::Matches($menuForSecond.Content, 'name="foodItemId" value="(\d+)"') | ForEach-Object { $_.Groups[1].Value } | Select-Object -Skip 1 -First 1
$r = Invoke-WebRequest "$BaseUrl/Cart/Add" -Method Post -Body @{ foodItemId = $m2; quantity = 1 } -WebSession $session -UseBasicParsing -MaximumRedirection 5
Check "Second item added" ($r.StatusCode -eq 200)

# quantity update
$cnt = Invoke-WebRequest "$BaseUrl/Cart/Count" -UseBasicParsing -WebSession $session | ConvertFrom-Json
Check "Cart count = 3 after update" ($cnt.count -eq 3) "got=$($cnt.count)"

# --- Checkout ---
$co = Invoke-WebRequest "$BaseUrl/Orders/Checkout" -UseBasicParsing -WebSession $session
Check "Checkout page 200" ($co.StatusCode -eq 200)

$coPost = Invoke-WebRequest "$BaseUrl/Orders/Checkout" -Method Post -WebSession $session -UseBasicParsing -MaximumRedirection 5 -Body @{
    CustomerName    = "Test Customer"
    PhoneNumber     = "9876543210"
    DeliveryAddress = "12 Test Street, Indiranagar, Bengaluru 560038"
    Notes           = "Please make it spicy"
}
Check "Checkout POST -> confirmation" ($coPost.Content -match "Order Placed Successfully")
$orderNo = if ($coPost.Content -match '(FF-[A-Z0-9]{5})') { $Matches[1] } else { "" }
Check "Order number generated" ($orderNo -ne "") "orderNo=$orderNo"

# invalid phone should fail validation (empty cart in this session means redirect, so check form errors directly with fresh session)
$badSess = $null
$r0 = Invoke-WebRequest "$BaseUrl/Menu" -UseBasicParsing -SessionVariable badSess
$fid0 = [regex]::Match($r0.Content, 'name="foodItemId" value="(\d+)"').Groups[1].Value
Invoke-WebRequest "$BaseUrl/Cart/Add" -Method Post -Body @{ foodItemId = $fid0; quantity = 1 } -WebSession $badSess -UseBasicParsing -MaximumRedirection 5 | Out-Null
try {
    $coBad = Invoke-WebRequest "$BaseUrl/Orders/Checkout" -Method Post -WebSession $badSess -UseBasicParsing -Body @{
        CustomerName = "X"; PhoneNumber = "123"; DeliveryAddress = "short"
    }
    Check "Invalid checkout rejected" ($coBad.Content -match "valid 10-digit|complete address")
} catch {
    Check "Invalid checkout rejected" ($_.Exception.Response.StatusCode.value__ -ge 400)
}

# --- Order history / tracking ---
$hist = Invoke-WebRequest "$BaseUrl/Orders/History" -UseBasicParsing -WebSession $session
Check "History shows order" ($hist.Content -match [regex]::Escape($orderNo))

$track = Invoke-WebRequest "$BaseUrl/Orders/Details?orderNumber=$orderNo" -UseBasicParsing
Check "Tracking page shows order" ($track.Content -match [regex]::Escape($orderNo))
Check "Tracking has status track" ($track.Content -match "ff-status-track")

$lookup = Invoke-WebRequest "$BaseUrl/Orders/History?lookupNumber=$orderNo&lookupPhone=9876543210" -UseBasicParsing
Check "Lookup by number+phone works" ($lookup.Content -match [regex]::Escape($orderNo))

# --- Admin ---
$adminHome = Invoke-WebRequest "$BaseUrl/Admin" -UseBasicParsing
Check "Admin unauthenticated redirects to login" (($adminHome.StatusCode -in 301, 302, 303, 307) -or ($adminHome.Content -match "Admin Login"))

$login = Invoke-WebRequest "$BaseUrl/Admin" -UseBasicParsing -MaximumRedirection 5
Check "Admin login page 200" ($login.Content -match "Admin Login")

$adminSess = $null
$r = Invoke-WebRequest "$BaseUrl/Admin/Login" -Method Post -Body @{ password = "FreshFork@2026" } -SessionVariable adminSess -UseBasicParsing -MaximumRedirection 5
Check "Admin login success -> dashboard" ($r.Content -match "Total Orders")

$r = Invoke-WebRequest "$BaseUrl/Admin/Foods" -UseBasicParsing -WebSession $adminSess
Check "Admin foods list" ($r.Content -match "Masala Dosa")

# Create food item
$r = Invoke-WebRequest "$BaseUrl/Admin/Save" -Method Post -UseBasicParsing -WebSession $adminSess -Body @{
    Name = "Test Paneer Roll"; Description = "Smoke test item"; Price = "99"; IsVeg = "true"; IsAvailable = "true"; CategoryId = "1"
} -MaximumRedirection 5
Check "Admin create food item" ($r.Content -match "Test Paneer Roll")

# Verify it appears on the public menu
$r = Invoke-WebRequest "$BaseUrl/Menu?q=Test+Paneer+Roll" -UseBasicParsing
Check "New item on public menu" ($r.Content -match "Test Paneer Roll")

# Edit it — find the new item's id from the foods list
$foods = Invoke-WebRequest "$BaseUrl/Admin/Foods?q=Test+Paneer+Roll" -UseBasicParsing -WebSession $adminSess
$mEdit = [regex]::Match($foods.Content, '/Admin/Edit/(\d+)')
$newId = $mEdit.Groups[1].Value
Check "Found new item id" ($newId -ne "")
$r = Invoke-WebRequest "$BaseUrl/Admin/Save" -Method Post -UseBasicParsing -WebSession $adminSess -Body @{
    Id = $newId; Name = "Test Paneer Roll"; Description = "Updated description"; Price = "129"; IsVeg = "true"; IsAvailable = "false"; CategoryId = "1"
} -MaximumRedirection 5
Check "Admin edit food item" ($r.Content -match "129|Updated description")

# Delete it (no orders reference it, so hard delete)
$r = Invoke-WebRequest "$BaseUrl/Admin/Delete/$newId" -Method Post -UseBasicParsing -WebSession $adminSess -MaximumRedirection 5
Check "Admin delete confirmed message" ($r.Content -match "deleted from the menu")
$r = Invoke-WebRequest "$BaseUrl/Menu?q=Test+Paneer+Roll" -UseBasicParsing
Check "Deleted item gone from menu" ($r.Content -match "No dishes found")

# Orders management
$orders = Invoke-WebRequest "$BaseUrl/Admin/Orders" -UseBasicParsing -WebSession $adminSess
Check "Admin orders list shows order" ($orders.Content -match [regex]::Escape($orderNo))
$oid = [regex]::Match($orders.Content, 'OrderDetails\?id=(\d+)|/Admin/OrderDetails/(\d+)').Groups
$orderId = ($orders.Content | Select-String -Pattern 'OrderDetails[^0-9]*(\d+)' | ForEach-Object { $_.Matches[0].Groups[1].Value } | Select-Object -First 1)
Check "Found order id" ($orderId)
$orderDetails = Invoke-WebRequest "$BaseUrl/Admin/OrderDetails/$orderId" -UseBasicParsing -WebSession $adminSess
$token = [regex]::Match($orderDetails.Content, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"').Groups[1].Value
$r = Invoke-WebRequest "$BaseUrl/Admin/UpdateOrderStatus" -Method Post -UseBasicParsing -WebSession $adminSess -Body @{ id = $orderId; status = "Preparing"; __RequestVerificationToken = $token } -MaximumRedirection 5
Check "Update order status" ($r.Content -match "Preparing")

# Category management (forms use antiforgery tokens)
$cats = Invoke-WebRequest "$BaseUrl/Admin/Categories" -UseBasicParsing -WebSession $adminSess
$token = [regex]::Match($cats.Content, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"').Groups[1].Value
$r = Invoke-WebRequest "$BaseUrl/Admin/CreateCategory" -Method Post -UseBasicParsing -WebSession $adminSess -Body @{ name = "Test Cat"; description = "temp"; displayOrder = "9"; __RequestVerificationToken = $token } -MaximumRedirection 5
Check "Create category" ($r.Content -match "Test Cat")
$cats = Invoke-WebRequest "$BaseUrl/Admin/Categories" -UseBasicParsing -WebSession $adminSess
# find the id inside the delete form that belongs to the "Test Cat" row
$catRow = [regex]::Match($cats.Content, '(?s)Test Cat.*?name="id" value="(\d+)"')
$catId = $catRow.Groups[1].Value
Check "Found Test Cat id" ($catId -ne "")
$token = [regex]::Match($cats.Content, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"').Groups[1].Value
$r = Invoke-WebRequest "$BaseUrl/Admin/DeleteCategory" -Method Post -UseBasicParsing -WebSession $adminSess -Body @{ id = $catId; __RequestVerificationToken = $token } -MaximumRedirection 5
Check "Delete category" ($r.Content -match "'Test Cat' deleted|Category 'Test Cat' deleted|deleted\.")
# categories with food items must be protected
$cats = Invoke-WebRequest "$BaseUrl/Admin/Categories" -UseBasicParsing -WebSession $adminSess
$protectedId = [regex]::Match($cats.Content, 'name="id" value="(\d+)"').Groups[1].Value
$token = [regex]::Match($cats.Content, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"').Groups[1].Value
$r = Invoke-WebRequest "$BaseUrl/Admin/DeleteCategory" -Method Post -UseBasicParsing -WebSession $adminSess -Body @{ id = $protectedId; __RequestVerificationToken = $token } -MaximumRedirection 5
Check "Category with foods protected" ($r.Content -match "Cannot delete|still has food items")

# Privacy + error pages
$r = Invoke-WebRequest "$BaseUrl/Home/Privacy" -UseBasicParsing
Check "Privacy page 200" ($r.StatusCode -eq 200)
$r = Invoke-WebRequest "$BaseUrl/Menu/Details/1" -UseBasicParsing
Check "Food details page" ($r.Content -match "Add to Cart|unavailable")

Write-Host ""
Write-Host "RESULTS: pass=$pass fail=$fail"
