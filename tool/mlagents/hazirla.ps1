# Windows karşılığı: tool/mlagents/hazirla.sh (aynı neden; kopya gitignore'da, tek kaynak unity/BirdieSmash).
$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot "..\..")
$H = "unity\BirdieEgitim\Assets"
Remove-Item -Recurse -Force "$H\Core", "$H\Resources\veri" -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force "$H\Core", "$H\Resources\veri" | Out-Null
Copy-Item "unity\BirdieSmash\Assets\BirdieSmash\Core\*.cs" "$H\Core\"
Copy-Item "unity\BirdieSmash\Assets\Resources\veri\*.json" "$H\Resources\veri\"
Write-Host "Core ve veri kopyalandi -> $H"
