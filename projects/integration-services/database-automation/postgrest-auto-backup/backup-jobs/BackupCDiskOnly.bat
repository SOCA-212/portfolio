@echo off
cd /d C:\Program Files\PostgreSQL\14\bin
set PGPASSWORD=cimtops
pg_dump -h localhost -U postgres -c irepodb > C:\iRepoBackup.sql
set PGPASSWORD=echo
REM Backup completed
echo DONE
pause