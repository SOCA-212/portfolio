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

        # data = ['241115-013', 'TPRU0415', '01234', '', '']
        
        lot_no, tpru_code, pdid, process, step = data[0: -1]
        last_remaining = ''
        last_lot_no = ''
        if (process, step) == ('Kiểm tra bằng mắt', 'Final'):
            m4 = CM4.CM4(lot_no=lot_no, tpru_code=tpru_code, pdid=pdid)
            temp = m4.last_remaining_stock_pending()
            last_remaining = temp['LastRemaining']
            last_lot_no = temp['LastLotNo']
            
        result = [
            {"item": "", "sheet": 1, "cluster": M4.IREP_FORM.PROCESS_DICT['LastRemaining'], "type": "string", "value": str(last_remaining)},
            {"item": "", "sheet": 1, "cluster": M4.IREP_FORM.PROCESS_DICT['LastLotNo'], "type": "string", "value": str(last_lot_no)}
        ]
        mappings = {"error": "", "mappings": result}
        print(json.dumps(mappings))

except Exception as e:
    mappings = {"error": str(e)}
    print(json.dumps(mappings))