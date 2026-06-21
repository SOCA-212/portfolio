@echo off
setlocal
set PGUSER=postgres
set PGHOST=localhost
set BACKUPDIR=C:\backups\pg_basebackup
set LOGFILE=C:\backups\pg_basebackup_log.txt
set PGBIN="C:\Program Files\PostgreSQL\14\bin"
set PGPASSFILE=C:\Users\Administrator\pg.pgpass

echo Starting base backup of the PostgreSQL cluster...
cd /d %PGBIN%

:: Clear previous log file content
echo. > %LOGFILE%

:: Create the backup directory if it does not exist
if not exist %BACKUPDIR% mkdir %BACKUPDIR%

:: Run the pg_basebackup command and log the output to a temporary file
:: Using a temporary file to capture the progress
set TEMPFILE=%TEMP%\pg_basebackup_output.tmp

:: Run the pg_basebackup command
pg_basebackup -U %PGUSER% -h %PGHOST% -D %BACKUPDIR% -v -P > %TEMPFILE% 2>&1

:: Display the temporary file content to the console and append it to the log file
for /f "delims=" %%i in (%TEMPFILE%) do (
    echo %%i
    echo %%i >> %LOGFILE%
)

:: Clean up temporary file
del %TEMPFILE%

if %ERRORLEVEL% NEQ 0 (
    echo Base backup failed. Check the log file for details. >> %LOGFILE%
    echo Base backup failed. Check the log file for details.
) else (
    echo Base backup completed successfully. >> %LOGFILE%
    echo Base backup completed successfully.
)

endlocal
pause
