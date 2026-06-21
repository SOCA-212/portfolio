# Version 1.2
from PyInstruct_Conn import *
from PyInstruct_PDF import *
from PyInstruct_GUI import *
import threading
import RPi.GPIO as GPIO

DownBtn = 16
UpBtn = 20 
PDF_Location = "/home/pi/Desktop/PyInstruct/troubleshootManual.pdf"
GPIO.setmode(GPIO.BCM)
root = Tk()

Window = MainWindow(root, "720x1215+0+0", "PyInstruct")

pdf = PDF_Miner(PDF_Location)

PreviousValue = 0
CurrentPLCValue = 0

GPIO.setup(DownBtn, GPIO.IN, pull_up_down=GPIO.PUD_UP)
GPIO.setup(UpBtn, GPIO.IN, pull_up_down=GPIO.PUD_UP)

GPIO.add_event_detect(DownBtn,
                      GPIO.FALLING,
                      callback= lambda x: Window.Button_On_Press(2),
                      bouncetime=200)

GPIO.add_event_detect(UpBtn,
                      GPIO.FALLING,
                      callback= lambda x: Window.Button_On_Press(1),
                      bouncetime=200)

def ShowInstruct(IssueNo: int):
    print(f"ShowInstruct {IssueNo}")
    toc = pdf.GetToC()
    Window.PDF_Show(pdf.GetPDFPage(toc[IssueNo][0],toc[IssueNo][1]))
    Window.StatusUpdate(f"Status: Error No: {IssueNo}")

def start():
    global PreviousValue
    T1 = threading.Thread(target=Window.PLC_Read)
    T1.start()
    #print(f"CurrentPLC Value = {Window.PLC_Value}")
    #print(f"Previous Value = {PreviousValue}")
    if Window.PLC_Value != PreviousValue:
        if Window.PLC_Value != 0:
            ShowInstruct(Window.PLC_Value)
        elif Window.PLC_Value == 0:
            Window.PDF_Show(pdf.GetPDFPage(pdf.LastPage,1))
            Window.StatusUpdate(f"Status: No Error")
        PreviousValue = Window.PLC_Value
    else:
        pass
    
    root.after(1000, start)
start()
#root.wm_attributes('-fullscreen', True)
root.mainloop()
