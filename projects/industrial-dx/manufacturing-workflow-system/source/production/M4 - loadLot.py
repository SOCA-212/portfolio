from defInv import *
from CException import *
import json
import sys
import CM4

try:
    if __name__ == '__main__':

        jsonData = json.loads(sys.stdin.readline())
        data = jsonData["data"]        
        CM4.CM4().check_form_status(form_status=data[-1])

        lot_no = data[0]
        m4 = CM4.CM4(lot_no=lot_no)
        result = m4.load_lot()
        mappings = {"error": "", "mappings": result}
        print(json.dumps(mappings))

except Exception as e:
    mappings = {"error": str(e)}
    print(json.dumps(mappings))