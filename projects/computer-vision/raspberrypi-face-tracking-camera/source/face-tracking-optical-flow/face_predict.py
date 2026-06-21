import numpy as np
import cv2
import glob
import os

face_cascade = cv2.CascadeClassifier('')
input = ""
t = 0
for im in glob.glob(os.path.join(input, "*")):
    im = cv2.imread(im, 0)
    faces = face_cascade.detectMultiScale(im, scaleFactor=1.05,
			minNeighbors=9, minSize=(30,30),
			flags=cv2.CASCADE_SCALE_IMAGE)
    if len(faces) > 0:
        t = t + 1
print (t)
