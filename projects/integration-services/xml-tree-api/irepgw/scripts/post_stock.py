import json
import csv
import sys
import datetime
try:
    jsonData = json.loads(sys.stdin.readline())
    pdata = jsonData['data']
    f = open("ex/stock_trn.csv", "a", encoding="Shift-JIS", newline="")
    data = [str(pdata[0]), str(pdata[1]), str(pdata[2]), str(datetime.datetime.now())]
    writer = csv.writer(f, delimiter=',', quotechar='"', quoting=csv.QUOTE_NONNUMERIC)
    writer.writerow(data)
    f.close()
    # Return in JSON
    mappings = {"error": "", "mappings": [{ "item": "chart1","sheet": 1,"cluster": 10,"type": "string","value" : "Registration completed "}]}
    print(json.dumps(mappings))
except Exception as e:
    mappings = {"error": " Error in python：" + str(e)}
    print(json.dumps(mappings))