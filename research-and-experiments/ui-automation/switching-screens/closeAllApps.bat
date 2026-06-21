@echo off
REM -- Close all running applications
taskkill /F /FI "STATUS eq RUNNING"