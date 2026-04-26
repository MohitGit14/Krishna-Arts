Write-Host "Restoring Krishna Arts Database locally..." -ForegroundColor Cyan

# Ensure LocalDB is running
sqllocaldb start mssqllocaldb

# Get the path to the included .bak file relative to this script
$bakFile = Join-Path $PSScriptRoot "krishna arts\KrishnaArtsDb.bak"

if (Test-Path $bakFile) {
    Write-Host "Found backup file: $bakFile" -ForegroundColor Yellow
    # Restore the database forcefully using localdb
    $q = "RESTORE DATABASE [KrishnaArtsDb] FROM DISK='$bakFile' WITH REPLACE"
    sqlcmd -S "(localdb)\mssqllocaldb" -Q $q
    
    if ($?) {
        Write-Host "✅ Database successfully restored with all data!" -ForegroundColor Green
    } else {
        Write-Host "❌ An error occurred restoring the database. Ensure no other apps are using it." -ForegroundColor Red
    }
} else {
    Write-Host "❌ Could not find KrishnaArtsDb.bak." -ForegroundColor Red
}

Write-Host "Press any key to close this window..."
$Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown") | Out-Null
