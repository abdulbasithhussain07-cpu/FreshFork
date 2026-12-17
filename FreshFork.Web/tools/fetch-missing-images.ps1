# Second pass for images the Commons search missed.
# Tries Commons search (with retries), then falls back to Wikipedia page images.
$ErrorActionPreference = "Continue"
$ProgressPreference = "SilentlyContinue"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$outDir = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot "..\wwwroot\images\foods"))
$UA = "FreshForkDemoApp/1.0 (food ordering demo; contact: hello@freshfork.in)"

# slug -> @{ CommonsQueries = @(...); WikiTitles = @(...) }
$plan = [ordered]@{
    "plain-dosa"           = @{ Commons = @("dosa", "masala dosa plate"); Wiki = @("Dosa") }
    "rava-dosa"            = @{ Commons = @("Rava dosa", "Dosa batter"); Wiki = @("Dosa") }
    "mini-tiffin"          = @{ Commons = @("thali meal", "banana leaf rice"); Wiki = @("Meals (India)", "Thali") }
    "butter-naan"          = @{ Commons = @("naan", "tandoori naan"); Wiki = @("Naan") }
    "schezwan-fried-rice"  = @{ Commons = @("chow mein", "fried noodles"); Wiki = @("Chow mein") }
    "veg-noodles"          = @{ Commons = @("noodles stir fry", "chow mein"); Wiki = @("Noodle") }
    "chicken-noodles"      = @{ Commons = @("lo mein", "egg noodles"); Wiki = @("Lo mein") }
    "paneer-manchurian"    = @{ Commons = @("manchurian", "paneer curry"); Wiki = @("Manchurian sauce") }
    "spring-rolls"         = @{ Commons = @("spring rolls", "fresh spring roll"); Wiki = @("Spring roll") }
    "chicken-biriyani"     = @{ Commons = @("chicken biryani", "kacchi biryani"); Wiki = @("Biryani") }
    "egg-biriyani"         = @{ Commons = @("egg biryani", "biryani eggs"); Wiki = @("Biryani") }
    "chicken-65-biriyani"  = @{ Commons = @("chicken biryani masala", "biryani chicken"); Wiki = @("Biryani") }
    "chicken-burger"       = @{ Commons = @("chicken burger", "burger fast food"); Wiki = @("List of fast food restaurants", "Fast food") }
    "cheese-burger"        = @{ Commons = @("cheeseburger", "burger"); Wiki = @("Cheeseburger") }
    "veg-pizza"            = @{ Commons = @("vegetarian pizza", "pizza margherita"); Wiki = @("Pizza") }
    "sandwich"             = @{ Commons = @("sandwich plate", "sandwich lunch"); Wiki = @("Sandwich") }
    "shawarma"             = @{ Commons = @("shawarma wrap", "shawarma"); Wiki = @("Shawarma") }
    "chicken-nuggets"      = @{ Commons = @("nuggets", "chicken strips"); Wiki = @("Chicken nugget") }
    "samosa"               = @{ Commons = @("samosa snack", "samosa chat"); Wiki = @("Samosa") }
    "chicken-lollipop"     = @{ Commons = @("chicken lollipop appetizer", "fried chicken wings"); Wiki = @("Chicken lollipop") }
    "popcorn"              = @{ Commons = @("popcorn bowl", "popcorn cinema"); Wiki = @("Popcorn") }
    "brownie"              = @{ Commons = @("brownie dessert", "chocolate brownie"); Wiki = @("Brownie") }
    "orange-juice"         = @{ Commons = @("orange juice", "fresh orange juice"); Wiki = @("Orange juice") }
    "apple-juice"          = @{ Commons = @("apple juice glass", "juice apple"); Wiki = @("Apple juice") }
    "badam-milk"           = @{ Commons = @("badam milk", "almond milk drink"); Wiki = @("Badam milk") }
    "rose-milk"            = @{ Commons = @("rose milk drink", "rose syrup drink"); Wiki = @("Rose milk") }
}

function Save-Thumb($url, $outPath) {
    Invoke-WebRequest -Uri $url -Headers @{ "User-Agent" = $UA } -OutFile $outPath -TimeoutSec 60
    $size = (Get-Item $outPath).Length
    if ($size -lt 8000) { Remove-Item $outPath -Force; return $false }
    return $true
}

function Try-Commons($queries, $slug, $outPath) {
    foreach ($q in $queries) {
        $api = "https://commons.wikimedia.org/w/api.php?action=query&format=json&generator=search" +
               "&gsrsearch=" + [uri]::EscapeDataString("filetype:bitmap $q") +
               "&gsrnamespace=6&gsrlimit=10&prop=imageinfo&iiprop=url|mime&iiurlwidth=640"
        for ($attempt = 1; $attempt -le 3; $attempt++) {
            try {
                $res = Invoke-RestMethod -Uri $api -Headers @{ "User-Agent" = $UA } -TimeoutSec 30
                if ($res.query.pages) {
                    $pages = $res.query.pages.PSObject.Properties.Value | Sort-Object { $_.index }
                    foreach ($p in $pages) {
                        $info = $p.imageinfo[0]
                        if ($info.mime -notin @("image/jpeg", "image/png")) { continue }
                        $url = if ($info.thumburl) { $info.thumburl } else { $info.url }
                        try {
                            if (Save-Thumb $url $outPath) {
                                Write-Host ("OK-COMMONS {0} <- {1}" -f $slug, $info.title)
                                return $true
                            }
                        } catch { Start-Sleep -Seconds 2 }
                    }
                }
                break
            } catch {
                Write-Host ("RETRY {0} attempt {1} : {2}" -f $slug, $attempt, $_.Exception.Message)
                Start-Sleep -Seconds 4
            }
        }
        Start-Sleep -Seconds 2
    }
    return $false
}

function Try-Wiki($titles, $slug, $outPath) {
    foreach ($t in $titles) {
        $api = "https://en.wikipedia.org/w/api.php?action=query&format=json&titles=" +
               [uri]::EscapeDataString($t) + "&prop=pageimages&piprop=thumbnail&pithumbsize=640&redirects=1"
        try {
            $res = Invoke-RestMethod -Uri $api -Headers @{ "User-Agent" = $UA } -TimeoutSec 30
            $pages = $res.query.pages.PSObject.Properties.Value
            foreach ($p in $pages) {
                if ($p.thumbnail -and $p.thumbnail.source) {
                    try {
                        if (Save-Thumb $p.thumbnail.source $outPath) {
                            Write-Host ("OK-WIKI    {0} <- {1}" -f $slug, $p.title)
                            return $true
                        }
                    } catch { Start-Sleep -Seconds 2 }
                }
            }
        } catch { Start-Sleep -Seconds 3 }
    }
    return $false
}

$failList = @()
foreach ($k in $plan.Keys) {
    $outPath = Join-Path $outDir "$k.jpg"
    if (Test-Path $outPath) { Write-Host "SKIP $k"; continue }
    $cfg = $plan[$k]
    $done = $false
    if (Try-Commons $cfg.Commons $k $outPath) { $done = $true }
    if (-not $done -and (Try-Wiki $cfg.Wiki $k $outPath)) { $done = $true }
    if (-not $done) { $failList += $k }
    Start-Sleep -Seconds 2
}
if ($failList.Count) { Write-Host ("STILL MISSING: " + ($failList -join ", ")) } else { Write-Host "ALL DONE" }