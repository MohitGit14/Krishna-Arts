# Krishna Arts - Publish and ZIP Helper script
# This script automates the generation of production-ready files.

Write-Host "Cleaning old publish folder..." -ForegroundColor Cyan
if (Test-Path .\publish) { Remove-Item -Recurse -Force .\publish }

Write-Host "Publishing project in Release mode..." -ForegroundColor Cyan
dotnet publish -c Release -o publish

if ($LASTEXITCODE -ne 0) {
    Write-Host "Error: dotnet publish failed!" -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "Creating ZIP archive for upload..." -ForegroundColor Cyan
$zipFile = "KrishnaArts_ReadyToUpload.zip"
if (Test-Path $zipFile) { Remove-Item $zipFile }

Compress-Archive -Path .\publish\* -DestinationPath $zipFile

Write-Host "`nSuccess! Upload '$zipFile' to your server." -ForegroundColor Green
Write-Host "Note: After uploading to SmarterASP.NET, use their File Manager to 'Unzip' the contents into your site root." -ForegroundColor Yellow
