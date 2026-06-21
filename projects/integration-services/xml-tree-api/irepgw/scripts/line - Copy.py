import sys
import matplotlib.pyplot as plt
import uuid
import json
import base64
import os



jssample = { "data":        
  [
    1,    
    2,
    3,
    4,
    5,
    1,
    2,
    3,
    4,
    5
  ]
}

jsonData = json.dumps(jssample)
chartDatas = json.loads(jsonData)['data']
x = []
y = []
x = x + [chartDatas[0]]
x = x + [chartDatas[1]]
x = x + [chartDatas[2]]
x = x + [chartDatas[3]]
x = x + [chartDatas[4]]
y = y + [float(chartDatas[5])]
y = y + [float(chartDatas[6])]
y = y + [float(chartDatas[7])]
y = y + [float(chartDatas[8])]
y = y + [float(chartDatas[9])]

plt.plot(x, y)
plt.show()