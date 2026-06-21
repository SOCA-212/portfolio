import numpy as np
import cv2
import os

window_path = ""
original_path = ""

cap = cv2.VideoCapture(0)
t = 0
i = 0
while(True):
    t = t + 1
    ret, frame = cap.read()
    x, y, w, h = (256, 176, 128, 128)

    if t == 20:
        t = 0
        i = i + 1
        print (i)
        window = frame[y : y + h, x : x + w]
        cv2.imshow('window', window)
        window = cv2.resize(window, (64, 64))
        win_path_name = str(i) + ".jpg"
        ori_path_name = str(i) + ".jpg"
        win_path_name = os.path.join(window_path, win_path_name)
        ori_path_name = os.path.join(original_path, ori_path_name)

        cv2.imwrite(win_path_name,window)
        cv2.imwrite(ori_path_name, frame)

    frame = cv2.rectangle(frame, (x, y), (x + w, y + h), 255, 2)
    cv2.imshow('', frame)
    k = cv2.waitKey(1) & 0xff
    if k == 27:
        break
