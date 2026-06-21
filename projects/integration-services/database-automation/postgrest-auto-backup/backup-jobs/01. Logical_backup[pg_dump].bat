@echo off
setlocal
set PGUSER=postgres
set PGDATABASE=irepodb
set BACKUPFILE=C:\backups\pg_dump_backup.sql
set LOGFILE=C:\backups\pg_dump_backup_log.txt
set PGBIN=C:\Program Files\PostgreSQL\14\bin

echo Starting backup of %PGDATABASE%...
cd /d "%PGBIN%"
pg_dump -U %PGUSER% -d %PGDATABASE% -F c -v -f "%BACKUPFILE%" > "%LOGFILE%" 2>&1

type "%LOGFILE%"
echo Backup completed. Check the log file for details.
endlocal
pause
