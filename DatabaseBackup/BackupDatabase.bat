@echo off
echo =============================================
echo   KRISHNA ARTS - Database Backup Tool
echo =============================================
echo.

set "BACKUP_DIR=%~dp0..\krishna arts"
set "BAK_FILE=%BACKUP_DIR%\KrishnaArtsDb.bak"

echo Target Backup File: %BAK_FILE%
echo.

echo Starting LocalDB...
sqllocaldb start mssqllocaldb

echo.
echo Performing Full Database Backup...
sqlcmd -S "(localdb)\mssqllocaldb" -Q "BACKUP DATABASE [KrishnaArtsDb] TO DISK='%BAK_FILE%' WITH FORMAT, MEDIANAME='KrishnaArtsBackup', NAME='Full Backup of KrishnaArtsDb'"

echo.
IF %ERRORLEVEL%==0 (
    echo =============================================
    echo   SUCCESS! Database backed up to:
    echo   %BAK_FILE%
    echo =============================================
) ELSE (
    echo ERROR: Backup failed. 
    echo 1. Make sure the database 'KrishnaArtsDb' exists in LocalDB.
    echo 2. Make sure you have 'SQL CMD' installed (comes with SSMS).
)

echo.
pause
