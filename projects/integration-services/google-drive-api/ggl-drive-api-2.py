import os
import win32serviceutil
import win32service
import win32event
import servicemanager
from watchdog.observers import Observer
from watchdog.events import FileSystemEventHandler
from google.oauth2.service_account import Credentials
from googleapiclient.discovery import build
from googleapiclient.http import MediaFileUpload

GOOGLE_DRIVE_FOLDER_NAME = 'Folder_02'
FOLDER_TO_WATCH = r"C:\ConMas\SettingFiles\output"

class GoogleDriveAPI:
    # Path to your service account JSON key file
    SERVICE_ACCOUNT_FILE = r"\\vmware-host\Shared Folders\Project\Okamoto\service-account.json"

    # Define scope for Google Drive access
    SCOPES = ['https://www.googleapis.com/auth/drive']

    # Authenticate using the service account
    def __init__(self):
        self.creds = Credentials.from_service_account_file(GoogleDriveAPI.SERVICE_ACCOUNT_FILE, scopes=GoogleDriveAPI.SCOPES)

        # Build the Google Drive API service
        self.service = build('drive', 'v3', credentials=self.creds)

    def get_folder_id(self, folder_name):
        """Finds the Google Drive folder ID by name."""

        self.folder_name = folder_name
        query = f"name = '{self.folder_name}' and mimeType = 'application/vnd.google-apps.folder'"
        
        results = self.service.files().list(q=query, fields="files(id, name)").execute()
        folders = results.get("files", [])

        if not folders:
            servicemanager.LogInfoMsg(f"Folder '{self.folder_name}' not found on Google Drive.")
            return None
        else:
            self.folder_id = folders[0]["id"]
            servicemanager.LogInfoMsg(f"Folder ID for '{self.folder_name}': {self.folder_id}")
            return self.folder_id

    # FOLDER_ID = '1wKKZ32S2l_CMSKiRguKXIDuKGoMUEh8T'

    def upload_to_drive(self, file_path, file_name):
        """
        Function to upload the detected PDF file to Google Drive.
        You should replace this with your actual Google Drive upload code.
        """
        servicemanager.LogInfoMsg(f"Uploading {file_path} to Google Drive...")
                
        """Uploads a file to Google Drive."""
        file_metadata = {
            "name": file_name,
            "parents": [self.folder_id]  # Upload to this folder
        }
        media = MediaFileUpload(file_path, resumable=True)

        file = self.service.files().create(
            body=file_metadata,
            media_body=media,
            fields="id"
        ).execute()
        servicemanager.LogInfoMsg(f"File uploaded: {file_name} (ID: {file['id']})")

class PDFHandler(FileSystemEventHandler):
    
    def on_created(self, event):
        if event.is_directory:
            return
        
        if event.src_path.endswith(".pdf"):

            pdf_filename = os.path.basename(event.src_path)  # Get file name
            servicemanager.LogInfoMsg(f"New PDF detected: {pdf_filename}")
            
            # Call your Google Drive upload function here
            gd = GoogleDriveAPI()
            gd.get_folder_id(GOOGLE_DRIVE_FOLDER_NAME)
            gd.upload_to_drive(event.src_path, pdf_filename)

        servicemanager.LogInfoMsg(f"Upload complete: {pdf_filename}")

class PDFWatcherService(win32serviceutil.ServiceFramework):
    _svc_name_ = "PDFWatcherService"
    _svc_display_name_ = "PDF Watcher Service"
    _svc_description_ = "Monitors a folder for new PDF files and uploads them to Google Drive."

    def __init__(self, args):
        super().__init__(args)
        self.stop_event = win32event.CreateEvent(None, 0, 0, None)
        self.observer = Observer()

    def SvcStop(self):
        self.ReportServiceStatus(win32service.SERVICE_STOP_PENDING)
        win32event.SetEvent(self.stop_event)
        self.observer.stop()
        self.observer.join()
        servicemanager.LogInfoMsg("PDFWatcherService has stopped.")

    def SvcDoRun(self):
        servicemanager.LogInfoMsg("PDFWatcherService is starting...")
        folder_to_watch = FOLDER_TO_WATCH

        event_handler = PDFHandler()
        self.observer.schedule(event_handler, folder_to_watch, recursive=False)
        self.observer.start()

        win32event.WaitForSingleObject(self.stop_event, win32event.INFINITE)
        servicemanager.LogInfoMsg("PDFWatcherService is stopping...")

if __name__ == '__main__':
    win32serviceutil.HandleCommandLine(PDFWatcherService)
