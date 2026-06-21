from defInv import *
from CException import *
import json
import sys
import CM3
try:
    if __name__ == '__main__':

        jsonData = json.loads(sys.stdin.readline())
        data = jsonData["data"]
        
        CM3.CM3().check_form_status(form_status=data[-1])

        lot_no = data[0]

        m3 = CM3.CM3(lot_no=lot_no)
        
        m3.log_start('M3')

        mappings = {"error": "", "mappings": m3.load_lot()}
        print(json.dumps(mappings))

except Exception as e:
    mappings = {"error": "Python Issue: " + str(e)}
    print(json.dumps(mappings))