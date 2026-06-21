@echo off
setlocal
set PGUSER=postgres
set BACKUPFILE=C:\backups\pg_dumpall_backup.sql
set LOGFILE=C:\backups\pg_dumpall_backup_log.txt
set PGBIN="C:\Program Files\PostgreSQL\14\bin"
set PGPASSFILE=C:\Users\Administrator\pg.pgpass

echo Starting backup of all databases...
cd /d %PGBIN%

:: Clear previous log file content
echo. > %LOGFILE%

:: Use a temporary file to store the output
set TEMPFILE=%TEMP%\pg_dumpall_output.tmp

:: Run the pg_dumpall command and log the output to both the console and the log file
pg_dumpall -U %PGUSER% -v > %BACKUPFILE% 2> %TEMPFILE%
type %TEMPFILE% >> %LOGFILE%
type %TEMPFILE%

:: Clean up temporary file
del %TEMPFILE%

::if %ERRORLEVEL% NEQ 0 (
::    echo Backup failed. Check the log file for details. >> %LOGFILE%
::    echo Backup failed. Check the log file for details.
::) else (
::    echo Backup completed successfully. >> %LOGFILE%
::    echo Backup completed successfully.
::)

endlocal
pause
