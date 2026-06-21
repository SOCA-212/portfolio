from ftplib import FTP
import os

ftp = FTP('<FTP_SERVER>')
ftp.login(user=os.getenv("FTP_USER"), passwd=os.getenv("FTP_PASSWORD"))

ftp.cwd('/iRepoBackup')
with open('C:\iRepoBackup.sql', 'rb') as f:
    ftp.storbinary('STOR iRepoBackup.sql', f)
    f.close()
ftp.quit()