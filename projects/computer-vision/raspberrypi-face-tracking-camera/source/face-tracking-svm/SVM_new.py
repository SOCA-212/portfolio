import glob
import joblib
import os
import numpy as np
from sklearn.svm import SVC
from sklearn.svm import LinearSVC


model_path = ""
feat_path = ""

# Classifiers supported
clf_type = 'LIN_SVM'


fds = []
labels = []
# Load the positive features
cnt = 0
for feat_path in glob.glob(os.path.join(feat_path, "*.feat")):
    fd = joblib.load(feat_path)
    #fd=fd.reshape(1, -1)
    cnt = cnt + 1

    fds.append(fd)
    if (cnt <= 500) :
        labels.append(1)
        continue
    if (cnt > 500) :
        labels.append(0)



# print np.array(fds).shape,len(labels)
if clf_type is "LIN_SVM":
    clf = LinearSVC()
    # print "Training a Linear SVM Classifier"
    clf.fit(fds, labels)
    # If feature directories don't exist, create them
    if not os.path.isdir(os.path.split(model_path)[0]):
        os.makedirs(os.path.split(model_path)[0])
    joblib.dump(clf, model_path)
    # print "Classifier saved to {}".format(model_path)
