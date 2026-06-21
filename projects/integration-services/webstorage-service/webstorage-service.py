import requests
import datetime
import pandas as pd
import os

serialList = [
    '523C14A0',
    '523C15A2',
    '523C15A4',
    '523C15A5',
    '523C15A6',
    '523C15A7',
    '523C15AF',
    '523C15B0',
    '523C15B1',
    '523C15B2',
    '523C15B3',
    '523C2D76',
    '523C2D79',
    '523C2D7A',
    '523C2D7C',
    '523C2D84',
]

# Load from environment variables instead of hardcoding
Excel_Path = os.getenv('EXCEL_PATH', './log.xlsx')

apiKey = os.getenv('API_KEY')
id = os.getenv('LOGIN_ID')
pw = os.getenv('LOGIN_PASS')
url = os.getenv('API_URL', 'https://api.webstorage-service.com/v1/devices/latest-data')

if not apiKey or not id or not pw:
    raise ValueError("Missing required environment variables: API_KEY, LOGIN_ID, LOGIN_PASS")

header = {
    'Content-Type': 'application/json',
    'X-HTTP-Method-Override': 'GET'
}
dtfr = pd.DataFrame()
for serial in serialList:
    body = {
        'api-key': apiKey,
        'login-id': id,
        'login-pass': pw,
        'remote-serial': serial
    }

    resp = requests.post(url=url, headers=header, json=body)
    deviceName = resp.json()['name']
    # dataList = [{deviceName, deviceName, deviceName, deviceName}]
    dataList = []
    for rec in resp.json()['data']:
        rec['unixtime'] = datetime.datetime.fromtimestamp(int(rec['unixtime']))
        # print(rec)
        # rec['deviceName'] = deviceName
        rec.update({'deviceName': deviceName})
        dataList.append(rec)
    dtfrPart = pd.DataFrame.from_dict(dataList)
    dtfr = pd.concat([dtfr, dtfrPart], axis= 1)

dtfr.to_excel(Excel_Path)

print(dtfr)
