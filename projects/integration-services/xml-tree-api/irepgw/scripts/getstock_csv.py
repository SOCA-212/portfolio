import sys
import json
import pandas as pd


try:
    jsonData = json.loads(sys.stdin.readline())

    reqdata = jsonData['data']

    #Find master
    csv_input = pd.read_csv(filepath_or_buffer="ex/stock_mst.csv", encoding="Shift-JIS", sep=",",quotechar='"')
    data_mst = csv_input[csv_input["parts_name"] == reqdata[0]]

    # Extract used quantity (extract only the value selected in the Single choice cluster and total)
    csv_output = pd.read_csv(filepath_or_buffer="ex/stock_trn.csv", names=["parts_name", 
    "stock_standard","number_of_use","update_time"],encoding="Shift-JIS", sep=",",quotechar='"')
    number_of_use = csv_output[csv_output["parts_name"] == reqdata[0]].sum()

    # Total master and quantity used
    total = int(data_mst.values[0,2] + number_of_use.values[2])

    # Return in JSON
    mappings = {"error": "", "mappings": [
    { "item": "item1" ,"sheet": 5,"cluster": 2,"type": "string","value" : str(data_mst.values[0,1])},
    { "item": "item2" ,"sheet": 5,"cluster": 3,"type": "string","value" : str(total)}
    ]}
    print(json.dumps(mappings))
    
except Exception as e:
    mappings = {"error": " Error in python：" + str(e)}
    print(json.dumps(mappings))