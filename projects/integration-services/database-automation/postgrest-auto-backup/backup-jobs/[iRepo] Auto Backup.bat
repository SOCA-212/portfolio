@echo off
cd /d C:\Program Files\PostgreSQL\14\bin
set PGPASSWORD=cimtops
pg_dump -h localhost -U postgres -c irepodb > C:\iRepoBackup.sql
set PGPASSWORD=echo
REM Backup completed
cd /d C:\Users\Administrator\Desktop
python FTP.py Upload to FTP server completed
REM Upload to FTP server completed
echo 124 | python downloadDoc.py
pause