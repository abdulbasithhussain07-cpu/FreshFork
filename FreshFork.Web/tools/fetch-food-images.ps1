# Downloads a relevant food photo per menu item from Wikimedia Commons
# (freely licensed images) into wwwroot/images/foods. Re-runnable: skips files that exist.
$ErrorActionPreference = "Continue"
$ProgressPreference = "SilentlyContinue"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$outDir = Join-Path $PSScriptRoot "..\wwwroot\images\foods"
$outDir = [System.IO.Path]::GetFullPath($outDir)
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$UA = "FreshForkDemoApp/1.0 (food ordering demo; contact: hello@freshfork.in)"

# slug -> search query on Wikimedia Commons
$manifest = [ordered]@{
    "idli" = "idli"
    "ghee-idli" = "ghee idli"
    "plain-dosa" = "dosa"
    "masala-dosa" = "masala dosa"
    "ghee-roast" = "masala dosa"
    "onion-dosa" = "onion dosa"
    "podi-dosa" = "podi dosa"
    "rava-dosa" = "rava dosa"
    "pongal" = "pongal"
    "poori-masala" = "poori masala"
    "vada" = "medu vada"
    "sambar-vada" = "medu vada"
    "uttapam" = "uttapam"
    "mini-tiffin" = "south indian breakfast"
    "chapati" = "chapati"
    "butter-naan" = "naan bread"
    "garlic-naan" = "naan"
    "paneer-butter-masala" = "paneer butter masala"
    "butter-chicken" = "butter chicken"
    "veg-fried-rice" = "vegetable fried rice"
    "dal-tadka" = "dal tadka"
    "palak-paneer" = "palak paneer"
    "chole-bhature" = "chole bhature"
    "vegetable-biryani" = "vegetable biryani"
    "chicken-fried-rice" = "chicken fried rice"
    "schezwan-fried-rice" = "chow mein"
    "veg-noodles" = "hakka noodles"
    "chicken-noodles" = "noodles dish"
    "gobi-manchurian" = "gobi manchurian"
    "paneer-manchurian" = "paneer manchurian"
    "chilli-chicken" = "chilli chicken"
    "spring-rolls" = "spring roll"
    "chicken-biriyani" = "biryani"
    "mutton-biriyani" = "mutton biryani"
    "egg-biriyani" = "egg biryani"
    "veg-biriyani" = "vegetable biryani"
    "hyderabadi-biriyani" = "hyderabadi biryani"
    "chicken-65-biriyani" = "chicken biryani"
    "chicken-burger" = "chicken burger"
    "veg-burger" = "vegetarian burger"
    "cheese-burger" = "cheeseburger"
    "chicken-pizza" = "pizza chicken"
    "veg-pizza" = "pizza"
    "french-fries" = "french fries"
    "sandwich" = "club sandwich"
    "shawarma" = "shawarma"
    "grilled-chicken" = "grilled chicken"
    "chicken-nuggets" = "chicken nugget"
    "samosa" = "samosa"
    "puffs" = "puff pastry snack"
    "chicken-65" = "chicken 65"
    "chicken-lollipop" = "chicken lollipop"
    "onion-pakoda" = "onion bhaji"
    "bajji" = "pakora"
    "popcorn" = "popcorn"
    "gulab-jamun" = "gulab jamun"
    "ice-cream" = "ice cream scoop"
    "brownie" = "chocolate brownie"
    "chocolate-cake" = "chocolate cake slice"
    "falooda" = "falooda"
    "fruit-salad" = "fruit salad bowl"
    "kulfi" = "kulfi"
    "fresh-lime-juice" = "lime juice"
    "orange-juice" = "orange juice glass"
    "apple-juice" = "apple juice"
    "mango-juice" = "mango juice"
    "badam-milk" = "badam milk"
    "rose-milk" = "rose milk"
    "cold-coffee" = "cold coffee"
    "milkshake" = "milkshake"
    "soft-drinks" = "soft drink glass"
    "water-bottle" = "bottled water"
    "hero" = "indian food thali"
}

function Fetch-Image($slug, $query, $outPath, $width) {
    $api = "https://commons.wikimedia.org/w/api.php?action=query&format=json&generator=search" +
           "&gsrsearch=" + [uri]::EscapeDataString("filetype:bitmap $query") +
           "&gsrnamespace=6&gsrlimit=8&prop=imageinfo&iiprop=url|mime&iiurlwidth=$width"
    try {
        $res = Invoke-RestMethod -Uri $api -Headers @{ "User-Agent" = $UA } -TimeoutSec 30
    } catch {
        Write-Host "FAIL-API  $slug : $($_.Exception.Message)"
        return $false
    }
    if (-not $res.query.pages) {
        Write-Host "FAIL-NORESULT $slug ($query)"
        return $false
    }
    $pages = $res.query.pages.PSObject.Properties.Value | Sort-Object { $_.index }
    foreach ($p in $pages) {
        $info = $p.imageinfo[0]
        if ($info.mime -notin @("image/jpeg", "image/png")) { continue }
        $url = if ($info.thumburl) { $info.thumburl } else { $info.url }
        try {
            Invoke-WebRequest -Uri $url -Headers @{ "User-Agent" = $UA } -OutFile $outPath -TimeoutSec 60
            $size = (Get-Item $outPath).Length
            if ($size -lt 8000) { Remove-Item $outPath -Force; continue }
            Write-Host ("OK      {0} <- {1} ({2} KB)" -f $slug, $info.title, [math]::Round($size/1KB))
            return $true
        } catch { Start-Sleep -Milliseconds 300 }
    }
    Write-Host "FAIL-DL     $slug ($query)"
    return $false
}

$ok = 0; $fail = 0
foreach ($k in $manifest.Keys) {
    $q = $manifest[$k]
    $outPath = Join-Path $outDir "$k.jpg"
    if (Test-Path $outPath) { $ok++; continue }
    if (Fetch-Image $k $q $outPath 640) { $ok++ } else { $fail++ }
    Start-Sleep -Milliseconds 400
}
Write-Host "DONE. ok=$ok fail=$fail"