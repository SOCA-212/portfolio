@echo off
cd /d C:\Program Files\PostgreSQL\14\bin
set PGPASSWORD=Enter Password
psql -h localhost -U postgres -d irepodb < C:\iRepoBackup.sql
set PGPASSWORD=echo
REM Backup completed