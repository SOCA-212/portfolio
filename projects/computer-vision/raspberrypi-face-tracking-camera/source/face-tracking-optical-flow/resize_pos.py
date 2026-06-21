import cv2
import os
import PIL.Image
import glob
import joblib

import numpy as np

input = ""
output = ""

for im_path in glob.glob(os.path.join(input, "*")):

    im = cv2.imread(im_path)
    im = cv2.resize(im, (64, 64))
    fd_name = os.path.split(im_path)[1].split(".")[0] + ".jpg"
    fd_path = os.path.join(output, fd_name)
    cv2.imwrite(fd_path, im)
