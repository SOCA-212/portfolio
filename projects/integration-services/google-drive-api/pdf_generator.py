import time
import os

start = 0
end = 100
dir = r'C:\Users\Administrator\Desktop\gd\Watch_Folder'
for i in range(start, end):
    path = os.path.join(dir, f'f_{i}.pdf')
    with open(path, mode='wb') as f:
        print('Done: ', i, f'/{end}')
    time.sleep(60)