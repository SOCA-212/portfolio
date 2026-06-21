from defInv import *
from CException import *
import json
import sys
import CM1

try:
    if __name__ == '__main__':

        jsonData = json.loads(sys.stdin.readline())
        data = jsonData["data"]

        m1 = CM1.CM1(plan_code=data[0])
        m1.plan_picking_status()
        
        m1.close_plan()
        # m1.log_all_done_record() #eliminate this if log partially using UPDATE
        
        mappings = {"error": "", "mappings": m1.show_MAT_picking()}
        print(json.dumps(mappings))

except Exception as e:
    mappings = {"error": str(e)}
    print(json.dumps(mappings))
