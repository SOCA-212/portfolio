import pandas as pd
import json
import sys
import io
from datetime import datetime
import pytz


try:
    jsonData = json.loads(sys.stdin.readline())
    data = jsonData["data"]
    
    i0 = str(data[0])     

    mappings = {"error": "", "mappings": [{ "item": "","sheet": 1,"cluster": 1,"type": "string","value" : ""}]}
    print(json.dumps(mappings))
except Exception as e:
    mappings = {"error": "Python Issue: " + str(e)}
    print(json.dumps(mappings))