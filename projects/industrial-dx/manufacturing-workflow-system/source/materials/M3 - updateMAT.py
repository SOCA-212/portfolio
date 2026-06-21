from defInv import *
from CException import *
import json
import sys
import CM3
from datetime import datetime

try:
    if __name__ == '__main__':

        jsonData = json.loads(sys.stdin.readline())
        data = jsonData["data"]

        date = data[2]

        CM3.CM3().check_form_status(form_status=data[-1])

        if not MAT_ON_LINE.is_available():
            raise Exception('MAT_ON_LINE is under processing.\nPlease try again.')
        
        saving_date = datetime.strptime(date, "%Y/%m/%d") + M3.IREP_FORM.CONFIG['AdvancedDays']
        this_dir = os.path.join(DIR_DICT.MAT_ISSUING_ROOT, str(saving_date.year), str(saving_date.month))
        this_path = os.path.join(this_dir, 'MAT Issuing.xlsx')

        if os.path.exists(this_path):
            if not MAT_ISSUING.is_available(this_path):
                raise Exception('MAT Issuing is under processing.\nPlease try again.')
        
        m3 = CM3.CM3(data=data)
        m3.check_prerequisites()
        m3.prepare_data()

        m3.update_mat_on_line()
        m3.update_db()
        m3.log_end('M3')
        try:
            m3.log_record()
        except Exception as e:
            raise LogException(e)
        mappings = {"error": "", 'mappings': [{"item": "", "sheet": 1, "cluster": M3.IREP_FORM.CONFIG['MessageCluster'], "type": "string", "value": M3.IREP_FORM.CONFIG['Message']}]}
        print(json.dumps(mappings))

except LogException as e:
    mappings = {"error": '', 'mappings': [{"item": "", "sheet": 1, "cluster": M3.IREP_FORM.CONFIG['MessageCluster'], "type": "string", "value": M3.IREP_FORM.CONFIG['Message']}]}
    print(json.dumps(mappings))

except Exception as e:
    mappings = {"error": str(e)}
    print(json.dumps(mappings))