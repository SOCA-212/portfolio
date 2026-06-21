import os
import glob
import cv2
import joblib
from skimage.feature import hog
import numpy as np

train_path = ""
feat_path = ""
des_type = 'HOG'


# If feature directories don't exist, create them
if not os.path.isdir(train_path):
    os.makedirs(train_path)

    # If feature directories don't exist, create them
if not os.path.isdir(feat_path):
    os.makedirs(feat_path)

for im_path in glob.glob(os.path.join(train_path, "*")):

    im = cv2.imread(im_path, 1)
    if des_type == "HOG":
        fd, hog_image = hog(im, orientations=9, pixels_per_cell=(8, 8), cells_per_block=(2, 2), block_norm="L2",
                            visualize=True, multichannel=True)
    fd_name = os.path.split(im_path)[1].split(".")[0] + ".feat"
    fd_path = os.path.join(feat_path, fd_name)
    joblib.dump(fd, fd_path)


