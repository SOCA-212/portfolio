from defInv import *
from CException import *
import json
import sys
import CM5V2

try:
    if __name__ == '__main__':

        jsonData = json.loads(sys.stdin.readline())
        data = jsonData["data"]
        m5 = CM5V2.CM5(data=data)
        m5.check_prerequisite()
        m5.reject()

        mappings = {"error": "", 'mappings': m5.return_rejected()}
        print(json.dumps(mappings))

except LogException as e:
    mappings = {"error": "", 'mappings': m5.return_rejected()}
    print(json.dumps(mappings))

except Exception as e:
    mappings = {"error": str(e)}
    print(json.dumps(mappings))