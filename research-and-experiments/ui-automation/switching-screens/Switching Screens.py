# from __future__ import print_function
import time
import win32gui
import win32com
import subprocess
import pygetwindow as gw
from win32com.client import Dispatch, pywintypes
import pyautogui

# Define the URL and the photo file
# url = "https://www.google.com"
url = 'https://apps.powerapps.com/play/e/default-38d54d56-4b87-4685-b3d9-b30f9ac12157/a/25d0b849-51c4-4fb4-a1a4-cf046fc4b960?tenantId=38d54d56-4b87-4685-b3d9-b30f9ac12157&hint=706cae24-e1d7-4303-8a3e-03df17e6ac1f&source=sharebutton&sourcetime=1695633182507'
photo = "file:///C:/Users/V2122/OneDrive%20-%20KDDI%20Viet%20Nam/Desktop/Project/THK. Activating Apps/KDDI.png"

logoTitle = 'KDDI.png'
edgeTitle = 'K-Energy'

def force_foreground(hwnd):
    shell = win32com.client.Dispatch("WScript.Shell")
    print('This hwnd: ', hwnd)
    try:
        win32gui.SetForegroundWindow(hwnd)
    except pywintypes.error as e:
        print(f"Failed to set window to foreground: {e}")
        shell.SendKeys('%{TAB}')
    time.sleep(1)

def get_hwnd(title):
    hwnd = win32gui.FindWindow(None, title)
    if hwnd is not None:
        return hwnd
    else:
        print(f"Window with title '{title}' not found.")
        return None

def openPhoto():
    photo_process = subprocess.Popen(['start', 'msedge', '-new-window', photo], shell=True)
    photo_process.wait()
    time.sleep(1)
    pyautogui.press('F11')
    time.sleep(1)
    all_window_titles = gw.getAllTitles()
    global photo_window_title
    photo_window_title =[title for title in all_window_titles if logoTitle in title][0]
    global photo_hwnd
    photo_hwnd = get_hwnd(photo_window_title)
    print('Microsoft Photo Title: ', photo_window_title, 'hwnd: ', photo_hwnd)

def openEdge():
    edge_process = subprocess.Popen(['start', 'msedge', '-new-window', url], shell=True)
    edge_process.wait()
    time.sleep(1)
    pyautogui.press('F11')
    time.sleep(1)
    all_window_titles = gw.getAllTitles()
    global edge_window_title
    edge_window_title =[title for title in all_window_titles if edgeTitle in title][0]
    global edge_hwnd
    edge_hwnd = get_hwnd(edge_window_title)
    print('Microsoft Edge Title: ', edge_window_title, 'hwnd:', edge_hwnd)

def isPhoto():
    all_window_titles = gw.getAllTitles()
    photo_window_titles =[title for title in all_window_titles if logoTitle in title]
    if len(photo_window_titles) == 1:
        return True
def isEdge():
    all_window_titles = gw.getAllTitles()
    edge_window_titles =[title for title in all_window_titles if edgeTitle in title]
    if len(edge_window_titles) == 1:
        return True
def close_photo():
    all_window_titles = gw.getAllTitles()
    photo_window_titles =[title for title in all_window_titles if logoTitle in title]
    for title in photo_window_titles:
        windows = gw.getWindowsWithTitle(title)
        for win in windows:
            win.close()
def close_edge():
    all_window_titles = gw.getAllTitles()
    edge_window_titles =[title for title in all_window_titles if edgeTitle in title]
    for title in edge_window_titles:
        windows = gw.getWindowsWithTitle(title)
        for win in windows:
            win.close()

openPhoto()
openEdge()
    
while True:
    time.sleep(3)
    if isPhoto() is None:
        close_photo()
        openPhoto()
    else:
        force_foreground(photo_hwnd)
    time.sleep(3)
    if isEdge() is None:
        close_edge()
        openEdge()
    else:
        force_foreground(edge_hwnd)