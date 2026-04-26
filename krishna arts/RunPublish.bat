@echo off
echo ======================================================
echo Krishna Arts - Production Publisher
echo ======================================================
echo.
echo Navigating to project directory...
cd "%~dp0"

echo Starting the Publish and Zip process...
powershell -ExecutionPolicy Bypass -File .\PublishAndZip.ps1

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo [ERROR] Something went wrong during the publish process.
    echo Please make sure you have the .NET SDK installed.
) else (
    echo.
    echo [SUCCESS] KrishnaArts_ReadyToUpload.zip has been created!
    echo Look for it in the current folder.
)
echo.
pause
