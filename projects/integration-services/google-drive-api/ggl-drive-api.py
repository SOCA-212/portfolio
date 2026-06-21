import win32serviceutil
import win32service
import win32event
from watchdog.observers import Observer
from watchdog.events import FileSystemEventHandler


class PDFHandler(FileSystemEventHandler):
    def on_created(self, event):
        if event.is_directory:
            return
        if event.src_path.endswith(".pdf"):
            print(f"New PDF detected: {event.src_path}")
            # Add your Google Drive upload function here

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

    def SvcDoRun(self):
        folder_to_watch = ".\\"
        event_handler = PDFHandler()
        
        self.observer.schedule(event_handler, folder_to_watch, recursive=False)
        self.observer.start()
        
        win32event.WaitForSingleObject(self.stop_event, win32event.INFINITE)

# Entry point to allow installation as a service
if __name__ == '__main__':
    win32serviceutil.HandleCommandLine(PDFWatcherService)
