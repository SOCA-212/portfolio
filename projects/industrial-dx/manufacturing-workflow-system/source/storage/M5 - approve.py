from defInv import *
from CException import *
import json
import sys
from datetime import datetime
import CM5V2

try:
    if __name__ == '__main__':

        jsonData = json.loads(sys.stdin.readline())
        data = jsonData["data"]

        date = data[0]

        if not TPRU_ON_LINE.is_available():
            raise Exception('TPRU_ON_LINE is under processing.\nPlease try again.')
        
        date = datetime.strptime(date, '%Y-%m-%d %H:%M:%S').date()
        saving_date = date + M5.IREP_FORM.CONFIG['AdvancedDays']

        this_dir = os.path.join(DIR_DICT.TO_STOCK_ROOT, str(saving_date.year), str(saving_date.month))
        this_path = os.path.join(this_dir, 'To Stock.xlsx')

        if os.path.exists(this_path):
            if not TO_STOCK.is_available(this_path):
                raise Exception('To Stock is under processing.\nPlease try again.')

        m5 = CM5V2.CM5(data=data)
        m5.check_prerequisite()
        m5.approve()

        mappings = {"error": "", 'mappings': m5.return_approved()}
        print(json.dumps(mappings))

except LogException as e:
    mappings = {"error": "", 'mappings': m5.return_approved()}
    print(json.dumps(mappings))

except Exception as e:
    mappings = {"error": str(e)}
    print(json.dumps(mappings))