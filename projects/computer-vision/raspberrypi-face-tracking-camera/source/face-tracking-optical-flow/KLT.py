import numpy as np
import cv2
from imutils.video import FPS


def bounding_box_naive(points):
    """returns a list containing the bottom left and the top right
    points in the sequence
    Here, we use min and max four times over the collection of points
    """
    top_left_x = min(point[0] for point in points)
    top_left_y = min(point[1] for point in points)
    bot_right_x = max(point[0] for point in points)
    bot_right_y = max(point[1] for point in points)

    return [(top_left_x, top_left_y), (bot_right_x, bot_right_y)]

face_cascade = cv2.CascadeClassifier('')
cap = cv2.VideoCapture(0)
# params for ShiTomasi corner detection
feature_params = dict( maxCorners = 100,
                       qualityLevel = 0.3,
                       minDistance = 7,
                       blockSize = 7 )

# Parameters for lucas kanade optical flow
lk_params = dict( winSize  = (15,15),
                  maxLevel = 2,
                  criteria = (cv2.TERM_CRITERIA_EPS | cv2.TERM_CRITERIA_COUNT, 10, 0.03))

# Create some random colors
color = np.random.randint(0,255,(100,3))

# Take first frame and find corners in it
ret, old_frame = cap.read()
old_gray = cv2.cvtColor(old_frame, cv2.COLOR_BGR2GRAY)
faces = face_cascade.detectMultiScale(old_gray, 1.3, 5)
if len(faces) > 0:
    x,y,w,h = faces[0]
    old_gray_face = old_gray[y : y + h, x : x + w]
    cv2.imshow('', old_gray_face)
    p0 = cv2.goodFeaturesToTrack(old_gray_face, mask = None, **feature_params)
    for i in range(0, len(p0)):
        p0[i] = p0[i] + (x, y)
# Create a mask image for drawing purposes
mask = np.zeros_like(old_frame)

fps = FPS().start()

while(1):
    ret,frame = cap.read()
    frame_gray = cv2.cvtColor(frame, cv2.COLOR_BGR2GRAY)

    # calculate optical flow
    p1, st, err = cv2.calcOpticalFlowPyrLK(old_gray, frame_gray, p0, None, **lk_params)

    # Select good points
    good_new = p1[st==1]
    good_old = p0[st==1]

    # draw the tracks
    for i,(new,old) in enumerate(zip(good_new,good_old)):
        a,b = new.ravel()
        c,d = old.ravel()
        #mask = cv2.line(mask, (a,b),(c,d), color[i].tolist(), 2)
        frame = cv2.circle(frame,(a,b),5,color[i].tolist(),-1)
    p2 = []
    for i in p1:
        p2.append(i)
    #(top_left_x, top_left_y), (bot_right_x, bot_right_y) = bounding_box_naive(p2)
    img = cv2.add(frame,mask)
    #img = cv2.rectangle(img, (top_left_x, top_left_y), (bot_right_x, bot_right_y), (0, 255, 0), 3)
    cv2.imshow('frame',img)
    k = cv2.waitKey(1) & 0xff
    if k == 27:
        break

    # Now update the previous frame and previous points
    old_gray = frame_gray.copy()
    p0 = good_new.reshape(-1,1,2)
    fps.update()
    fps.stop()
    print("[INFO] approx. FPS: {:.2f}".format(fps.fps()))

cv2.destroyAllWindows()
cap.release()
