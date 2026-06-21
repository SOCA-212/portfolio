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
        if m1.Plan_Picking_Status != None:
            mappings = {"error": "", "mappings": m1.show_MAT_picking()}
            print(json.dumps(mappings))
        elif m1.Plan_Picking_Status == None:
            m1.plan2sql_printing()
            m1.provide_data_for_printing()
            m1.check_MAT_under_processing()
            mappings = {"error": "", "mappings": m1.data_by_formula()}
            print(json.dumps(mappings))

except Exception as e:
    mappings = {"error": str(e)}
    print(json.dumps(mappings))
