# import necessary packages
import imutils
import cv2
import numpy as np
import time

class ObjCenter:
	def __init__(self, haarPath):
		# load OpenCV's Haar cascade face detector
		self.detector = cv2.CascadeClassifier(haarPath)

	def update(self, frame, frameCenter, lastWindow):
		# convert the frame to grayscale
		gray = cv2.cvtColor(frame, cv2.COLOR_BGR2GRAY)
		#gray = cv2.equalizeHist(gray)

		# detect all faces in the input frame
		rects = self.detector.detectMultiScale(gray, scaleFactor=1.05,
			minNeighbors=9, minSize=(30, 30),
			flags=cv2.CASCADE_SCALE_IMAGE)
		
		
		# check to see if a face was found
		if len(rects) > 0:
			# extract the bounding box coordinates of the face and
			# use the coordinates to determine the center of the
			# face
			(x, y, w, h) = rects[0]
			(a, b, c, d)=(x, y, w, h)
			faceX = int(x + (w / 2.0))
			faceY = int(y + (h / 2.0))
			lastWindow = (x, y, w, h) 
			return ((faceX, faceY), (x, y, w, h), lastWindow)
			
		if lastWindow is not None:
			(a, b, c, d) = lastWindow	
			(x, y, w, h) = lastWindow
			roi = frame[y:y + h, x:x + w]
			#frame = cv2.rectangle(frame, (x, y), (x + w, y + h), (255, 0, 0), 2)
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
			
				# apply meanshift to get the new location
			ret, track_window = cv2.meanShift(dst, track_window, term_crit)
			x, y, w, h = track_window
			faceX = int(x + (w / 2.0))
			faceY = int(y + (h / 2.0))
			#img2 = cv2.rectangle(frame, (x, y), (x + w, y + h), 255, 2)
			#cv2.imshow('img2', img2)
			#cv2.waitKey(1)
			lastWindow = (x, y, w, h) 
			return ((faceX, faceY), (x, y, w, h), lastWindow)


			# return the center (x, y)-coordinates of the face

		# otherwise no faces were found, so return the center of the
		# frame
		if lastWindow is None:
			return (frameCenter, None, None)

