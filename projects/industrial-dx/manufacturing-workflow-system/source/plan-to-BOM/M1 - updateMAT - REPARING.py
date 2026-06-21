from defInv import *
from CException import *
import json
import sys
import pyodbc
import CM1
from datetime import datetime

try:
    if __name__ == '__main__':

        jsonData = json.loads(sys.stdin.readline())
        data = jsonData["data"]

        m1_check = CM1.CM1(plan_code=data[-1])
        m1_check.plan_picking_status()

        if m1_check.Plan_Picking_Status == None:
            raise Exception('This PlanCode is not confirmed yet.')

        elif m1_check.Plan_Picking_Status == 'Completed':
            raise Exception('This PlanCode is already completed.')
                    
        elif m1_check.Plan_Picking_Status == 'Processing':
            if m1_check.all_done():
                raise Exception('All the MATs are Done.')
            
            if not MAT_ON_LINE.is_available():
                raise Exception('MAT_ON_LINE is under processing.\nPlease try again.')
            
            saving_date = datetime.now() + M1.IREP_FORM.CONFIG['AdvancedDays']
            this_dir = os.path.join(DIR_DICT.MAT_REQUEST_ROOT, str(saving_date.year), str(saving_date.month))
            this_path = os.path.join(this_dir, 'MAT Request.xlsx')
            if os.path.exists(this_path):
                if not MAT_REQUEST.is_available(this_path):
                    raise Exception('MAT Request is under processing.\nPlease try again.')
            
            m1 = CM1.CM1(data=data)
            m1.get_approved_df()
            m1.construct_metadata()

            m1.check_if_any_mat_done()

            if m1.mat_request_df_apply.empty:
                mappings = {"error": "", "mappings": m1.show_MAT_picking()}
                print(json.dumps(mappings))
            
            m1.process_metadata()
            
            m1.update_mat_on_line()
            m1.update_db()
            
            m1.log_end()
            try:
                m1.log_all_done_record() #enable this if log partially using UPDATE
            except Exception as e:
                raise LogException(e)
            mappings = {"error": "", "mappings": m1.show_MAT_picking()}
            print(json.dumps(mappings))

except LogException as e:
    mappings = {"error": "", "mappings": m1.show_MAT_picking()}
    print(json.dumps(mappings))

except Exception as e:
    mappings = {"error": str(e)}
    print(json.dumps(mappings))