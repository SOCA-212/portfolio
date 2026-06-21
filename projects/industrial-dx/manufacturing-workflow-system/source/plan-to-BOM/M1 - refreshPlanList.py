from defInv import *
from CException import *
import json
import CM1

try:
    if __name__ == '__main__':

        CM1.CM1.refresh_plan_list()
        mappings = {"error": "", "mappings": ''}
        print(json.dumps(mappings))

except Exception as e:
    mappings = {"error": "Python Issue: " + str(e)}
    print(json.dumps(mappings))