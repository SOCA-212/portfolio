from defInv import *
from CException import *
import json
import sys
import CM5V2

try:
    if __name__ == '__main__':

        jsonData = json.loads(sys.stdin.readline())
        data = jsonData["data"]
        m5 = CM5V2.CM5(part_no=data[0], pdid=data[1])
        result = m5.load_to_stock_pending()
                        
        mappings = {"error": "", 'mappings': result}
        print(json.dumps(mappings))
except Exception as e:
    mappings = {"error": "Python Issue: " + str(e)}
    print(json.dumps(mappings))()