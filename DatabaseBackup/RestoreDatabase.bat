@echo off
echo =============================================
echo   KRISHNA ARTS - Database Restore Tool
echo =============================================
echo.

set BAK_FILE=%~dp0KrishnaArtsDb.bak

IF NOT EXIST "%BAK_FILE%" (
    set BAK_FILE=%~dp0..\krishna arts\KrishnaArtsDb.bak
)

IF NOT EXIST "%BAK_FILE%" (
    echo ERROR: KrishnaArtsDb.bak not found!
    echo Tested locations:
    echo 1. %~dp0KrishnaArtsDb.bak
    echo 2. %~dp0..\krishna arts\KrishnaArtsDb.bak
    echo.
    echo Please make sure KrishnaArtsDb.bak exists in one of these folders.
    pause
    exit /b
)

echo Found database backup: %BAK_FILE%
echo.
echo Starting LocalDB...
sqllocaldb start mssqllocaldb

echo.
echo Restoring database... (this may take 30 seconds)
sqlcmd -S "(localdb)\mssqllocaldb" -Q "IF EXISTS (SELECT name FROM sys.databases WHERE name = 'KrishnaArtsDb') ALTER DATABASE [KrishnaArtsDb] SET SINGLE_USER WITH ROLLBACK IMMEDIATE"
sqlcmd -S "(localdb)\mssqllocaldb" -Q "RESTORE DATABASE [KrishnaArtsDb] FROM DISK='%BAK_FILE%' WITH REPLACE, MOVE 'KrishnaArtsDb' TO 'C:\Users\%USERNAME%\KrishnaArtsDb.mdf', MOVE 'KrishnaArtsDb_log' TO 'C:\Users\%USERNAME%\KrishnaArtsDb_log.ldf'"

echo.
IF %ERRORLEVEL%==0 (
    echo =============================================
    echo   SUCCESS! Database restored with all data!
    echo   You can now open and run the project.
    echo =============================================
) ELSE (
    echo ERROR: Something went wrong. Make sure SQL Server LocalDB is installed.
    echo You can install it from: https://aka.ms/sqllocaldb
)

echo.
pause
