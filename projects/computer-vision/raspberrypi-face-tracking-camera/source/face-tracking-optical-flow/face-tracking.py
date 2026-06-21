import numpy as np
import cv2
from imutils.video import FPS

face_cascade = cv2.CascadeClassifier('')

cap = cv2.VideoCapture(0)
ret, frame = cap.read()

    ### Face Detection
faces = face_cascade.detectMultiScale(frame,scaleFactor=1.05,
			minNeighbors=9, minSize=(30, 30),
			flags=cv2.CASCADE_SCALE_IMAGE)
if len(faces) > 0:
    (x, y, w, h) = faces[0]
    cv2.imshow('face', frame[y : y + h, x : x + w])
fps = FPS().start()

while(True):

    # Capture frame-by-frame
    ret, frame = cap.read()

    ### Face Detection


    (a, b, c, d)=(x, y, w, h)
    #frame = cv2.rectangle(frame, (x, y), (x + w, y + h), (255, 0, 0), 2)
    roi = frame[y : (y + h), x : (x + w)]
    cv2.imshow('', roi)
    track_window=(a, b, c, d)
    # implement Camshift
    hsv_roi = cv2.cvtColor(frame, cv2.COLOR_BGR2HSV)
    mask = cv2.inRange(hsv_roi, np.array((0., 60., 32.)), np.array((180., 255., 255.)))
    roi_hist = cv2.calcHist([hsv_roi], [0], mask, [180], [0, 180])
    cv2.normalize(roi_hist, roi_hist, 0, 255, cv2.NORM_MINMAX)

    # Setup the termination criteria, either 10 iteration or move by atleast 1 pt
    term_crit = (cv2.TERM_CRITERIA_EPS | cv2.TERM_CRITERIA_COUNT, 10, 1)

    hsv = cv2.cvtColor(frame, cv2.COLOR_BGR2HSV)
    dst = cv2.calcBackProject([hsv], [0], roi_hist, [0, 180], 1)
    ret, thresh = cv2.threshold(dst, 50, 255, 0)
    thresh = cv2.merge((thresh, thresh, thresh))
    res = cv2.bitwise_and(frame, thresh)
    cv2.imshow('res', res[y : y + h, x : x + w])
    # apply meanshift to get the new location
    ret, track_window = cv2.meanShift(dst, track_window, term_crit)

    # Draw it on image
    #pts = cv2.boxPoints(ret)
    #pts = np.int0(pts)
    #img2 = cv2.polylines(frame, [pts], True, 255, 2)
    #cv2.imshow('img2', img2)
    x, y, w, h = track_window
    cv2.imshow('dst', dst[y : y + h, x : x + w])

    img2 = cv2.rectangle(frame, (x, y), (x + w, y + h), 255, 2)
    cv2.imshow('img2', img2)

    k = cv2.waitKey(1) & 0xff
    if k == 27:
        break
    fps.update()
    fps.stop()
    print("[INFO] approx. FPS: {:.2f}".format(fps.fps()))


cv2.destroyAllWindows()
cap.release()
