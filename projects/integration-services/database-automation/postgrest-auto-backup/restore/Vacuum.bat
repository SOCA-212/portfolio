@echo off
cd /d C:\Program Files\PostgreSQL\14\bin
set /p dbname="Enter the database name: "
set /p user="Enter the username: "
psql -U %user% -d %dbname% -c "VACUUM;"
echo DONE
pause