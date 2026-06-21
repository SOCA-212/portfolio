from defInv import *
from CException import *
import json
import sys
import CM1
import pandas as pd

try:
    if __name__ == '__main__':

        jsonData = json.loads(sys.stdin.readline())
        data = jsonData["data"]

        plan_code = data[0]
        query = f"SELECT * FROM {MasterLot.TEMP_DB_NAME} WHERE PlanCode = '{plan_code}'"
        df = pd.read_sql(query, con=ENGINE)
        if df.empty:
            raise Exception('PlanCode ' + plan_code + ' is not calculated yet')

        m1 = CM1.CM1(plan_code=plan_code)
        m1.plan_picking_status()

        if m1.Plan_Picking_Status == None:
            m1.init_M1_data()
            
        mappings = {"error": "", "mappings": m1.show_MAT_picking()}
        print(json.dumps(mappings))                

except Exception as e:
    mappings = {"error": str(e)}
    print(json.dumps(mappings))