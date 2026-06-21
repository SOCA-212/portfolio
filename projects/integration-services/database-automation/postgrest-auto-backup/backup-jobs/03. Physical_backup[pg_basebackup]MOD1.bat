@echo off
setlocal
set PGUSER=postgres
set PGHOST=localhost
set BACKUPDIR=C:\backups\pg_basebackup
set LOGFILE=C:\backups\pg_basebackup_log.txt
set PGBIN="C:\Program Files\PostgreSQL\14\bin"
set PGPASSFILE=C:\Users\Administrator\pg.pgpass

echo Starting base backup of the PostgreSQL cluster...
cd /d "%PGBIN%"

:: Clear previous log file content
echo. > "%LOGFILE%"

:: Create the backup directory if it does not exist
if not exist "%BACKUPDIR%" mkdir "%BACKUPDIR%" 2>nul

:: Use a temporary file to store the output
set TEMPFILE=%TEMP%\pg_basebackup_output.tmp

:: Start pg_basebackup and redirect its output to a temporary file
start /b pg_basebackup -U %PGUSER% -h %PGHOST% -D "%BACKUPDIR%" -Ft -v -P > "%TEMPFILE%" 2>&1

:: Continuously read from the temporary file and display the output in real-time
:loop
if exist "%TEMPFILE%" (
    for /f "delims=" %%i in ('type "%TEMPFILE%"') do (
        echo %%i
        echo %%i >> "%LOGFILE%"
    )
    timeout /t 1 >nul
    goto loop
)

:: Wait a bit to ensure all output is processed
timeout /t 10 >nul

:: Clean up temporary file
del "%TEMPFILE%"

:: Check for errors
if %ERRORLEVEL% NEQ 0 (
    echo Base backup failed. Check the log file for details. >> "%LOGFILE%"
    echo Base backup failed. Check the log file for details.
) else (
    echo Base backup completed successfully. >> "%LOGFILE%"
    echo Base backup completed successfully.
)

endlocal
pause
