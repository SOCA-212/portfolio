@echo off
setlocal

:: Set environment variables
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

:: Remove existing backup directory and its contents, if it exists
if exist "%BACKUPDIR%" (
    echo Removing existing backup directory...
    rmdir /s /q "%BACKUPDIR%"
)

:: Create the backup directory
mkdir "%BACKUPDIR%"

:: Use a temporary file to store the output
set TEMPFILE=%TEMP%\pg_basebackup_output.tmp
set LASTPOS=0

:: Start pg_basebackup and redirect its output to a temporary file
start /b cmd /c "pg_basebackup -U %PGUSER% -h %PGHOST% -D "%BACKUPDIR%" -Fp -v -P > "%TEMPFILE%" 2>&1"

:: Continuously read from the temporary file and display the new lines
:loop
if exist "%TEMPFILE%" (
    for /f "delims=" %%i in ('type "%TEMPFILE%"') do (
        set "LINE=%%i"
        call :print_new_lines
    )
    :: Wait for some time before checking again
    timeout /t 1 >nul
    :: Check if the process is still running
    tasklist /FI "IMAGENAME eq pg_basebackup.exe" | find /I "pg_basebackup.exe" >nul
    if %ERRORLEVEL% NEQ 0 goto endloop
    goto loop
)

:endloop
:: Ensure all remaining output is processed
for /f "skip=%LASTPOS% delims=" %%i in ('type "%TEMPFILE%"') do (
    echo %%i
    echo %%i >> "%LOGFILE%"
)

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
goto :eof

:print_new_lines
set "NEWPOS=%LASTPOS%"
for /f "tokens=1* delims=:" %%A in ('findstr /n "^" "%TEMPFILE%"') do (
    if %%A gtr %LASTPOS% (
        echo %%B
        echo %%B >> "%LOGFILE%"
    )
    set "NEWPOS=%%A"
)
set "LASTPOS=%NEWPOS%"
goto :eof
