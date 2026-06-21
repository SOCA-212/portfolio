from defInv import *
from CException import *
import json
import sys
import CM4
from datetime import datetime

try:
    if __name__ == '__main__':

        jsonData = json.loads(sys.stdin.readline())
        data = jsonData["data"]
        CM4.CM4().check_form_status(form_status=data[-1])

        if not TPRU_ON_LINE.is_available():
            raise Exception('TPRU_ON_LINE is under processing.\nPlease reload Last Remaining and try again.')
        
        saving_date = datetime.now().replace(microsecond=0).date() + M4.IREP_FORM.CONFIG['AdvancedDays']
        this_dir = os.path.join(DIR_DICT.PRODUCTION_ROOT, str(saving_date.year), str(saving_date.month))
        this_path = os.path.join(this_dir, 'Production Record.xlsx')

        if os.path.exists(this_path):
            if not PRODUCTION_RECORD.is_available(this_path):
                raise Exception('Production Record is under processing.\nPlease try again.')

        m4 = CM4.CM4(data=data)
        mesg = 'LOG'

        if (m4.data['Process'], m4.data['Step']) == ('Kiểm tra bằng mắt', 'Final'):

            if not m4.data['ToStock']:
                mesg = 'PASS'
                pass

            # elif float(m4.data['ToStock']) == 0:
            #     m4.update_TPRU_on_line()
            #     mesg = 'TPRU_ON_LINE'
            
            else:
                m4.to_stock()
                mesg = 'TO_STOCK'
        try:
            m4.record()
        except Exception as e:
            raise LogException(e)

        mappings = {"error": "", 'mappings': [{"item": "", "sheet": 1, "cluster": M4.IREP_FORM.CONFIG['MessageCluster'], "type": "string", "value": mesg}]}
        print(json.dumps(mappings))

except LogException as e:
    mappings = {"error": '', 'mappings': [{"item": "", "sheet": 1, "cluster": M4.IREP_FORM.CONFIG['MessageCluster'], "type": "string", "value": mesg}]}
    print(json.dumps(mappings))

except Exception as e:
    mappings = {"error": str(e)}
    print(json.dumps(mappings))