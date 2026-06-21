import cv2
import os
import imutils
from imutils.video import FPS

face_cascade = cv2.CascadeClassifier(
    '')
output = ""

cap = cv2.VideoCapture(0)
"""t = 0
d = 0"""
fps = FPS().start()

while (True):

    """if d == 10:
        break
    if t == 10:
        t = 0"""
    # Capture frame-by-frame
    ret, frame = cap.read()

    ### Face Detection
    faces = face_cascade.detectMultiScale(frame,scaleFactor=1.05,
			minNeighbors=9, minSize=(30, 30),
			flags=cv2.CASCADE_SCALE_IMAGE)

    if len(faces) > 0:
        #t = t + 1
        (x, y, w, h) = faces[0]
        """if t == 10:
            d = d + 1
            # cv2.rectangle(frame, (x, y), (x + w, y + h), (255, 0, 0), 2)
            face = frame[y: y + h, x: x + w]
            #face = cv2.resize(face, (96, 96))
            cv2.imshow('face', face)
            fd_name = str(d) + ".jpg"
            fd_path = os.path.join(output, fd_name)
            cv2.imwrite(fd_path, frame)
            k = 0"""
    cv2.rectangle(frame, (x, y), (x + w, y + h), (255, 0, 0), 2)
    cv2.imshow('frame', frame)
    k = cv2.waitKey(1) & 0xff
    if k == 27:
        break
    fps.update()
    fps.stop()
    print("[INFO] approx. FPS: {:.2f}".format(fps.fps()))
cv2.destroyAllWindows()
cap.release()
