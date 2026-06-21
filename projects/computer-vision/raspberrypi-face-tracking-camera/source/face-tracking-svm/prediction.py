import cv2
import numpy as np
import os
import glob
import joblib
from skimage.feature import hog
from sklearn.svm import LinearSVC
from skimage.transform import pyramid_gaussian
from imutils.object_detection import non_max_suppression
import imutils
import matplotlib as plt
from sklearn.preprocessing import StandardScaler


des_type="HOG"
pos_test_ph=""
neg_test_ph=""
model_path = ""
#model_path = ""

X=np.zeros((181, 1764))
cnt=0
for im_path in glob.glob(os.path.join(pos_test_ph, "*")):

    im = cv2.imread(im_path, 1)
    if des_type == "HOG":
        fd, hog_image = hog(im, orientations=9, pixels_per_cell=(8, 8), cells_per_block=(2, 2), block_norm="L2",
                            visualize=True, multichannel=True)
        fd=fd.reshape(1, -1)

        X[cnt, :]=fd


        cnt = cnt + 1
clf = joblib.load(model_path)
predicted=clf.predict(X)
predicted=predicted.reshape(1,-1)

cnt=0
for i in range(0, predicted.shape[1]):
    if (predicted[0, i]==1) :
        cnt=cnt+1
print(cnt)

