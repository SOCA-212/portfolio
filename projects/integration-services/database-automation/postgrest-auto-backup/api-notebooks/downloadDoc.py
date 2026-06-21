import requests
import xml.etree.ElementTree as ET
import sys

path = "C:\\Users\\Administrator\\Desktop\\New Folder\\EKI\\downloadedDoc" #change your path according to your enviornment

API_URL = "https://irdtbr3a9d.conmas-i-reporter.com/ConMasAPI5Z47AC/Rests/APIExecute.aspx"

Login_Params = {
    'command': 'Login',
    'user': 'conmasadmin',
    'password': 'QUXQQUQP'
}

# FormIDListStr = '32,33,34,42,43,45,47,103,108,110,112,114,115,116,118,119,120,121,122,123,124,125,126,127,128,129,130,132,133,134,136,137,138,141,142,165,181,182,183,41,31,35,36,44,46,101,102,104,105,106,107,109,111,113,117,131,135,139,140,166,185'
FormIDListStr = sys.stdin.readline()

with requests.Session() as session:
    LoginResponse = session.post(API_URL, data=Login_Params)
    root = ET.fromstring(LoginResponse.text)
    
    if root[0][0].text == '0': #if loggin sucessfully
        # print("Login sucessfully!")
        #Form ID Parameter
        Doc_Params_1 = {
            'command' : 'GetReportList',
            'labelId' : - 9,
            'itemTargetLabel': '',
            'itemTargetSheet': '',
            'itemTargetSet': '',
            'itemTargerBook': '',
            'publicStatus': '2',
            'editStatus': '4',
            'word': '',
            'wordTargetName':'',
            'wordTargetValue': '',
            'wordTargetRemarks': '',
            'History':'',
            'urlSchemeMode': 2,
            'registTimeFrom': '',
            'registTimeTo': '',
            'updateTimeFrom': '',
            'updateTimeTo': '',
            'systemKey1':'',
            'systemKey2':'',
            'systemKey3':'',
            'systemKey4':'',
            'systemKey5':'',
            'definition': FormIDListStr,
            'drfinitionHistory': ''
        }

        #get Form list
        DocIDList_Response = session.get(API_URL, data=Doc_Params_1)
        Forms=ET.fromstring(DocIDList_Response.content)
        # Forms[0][0][1].text
        items = Forms[0].findall('item')

        # Download Forms
        counter = 0
        for item in items:
            if item.find('type').text != '0' :
                FormID = item.find('itemId').text
                FormName = item.find('name').text
                # print (f"Downloading: DocID: {FormID}, Form Name: {FormName}")
                #Download Document API Param
                
                #Document ID Parameter
                Doc_Params_4 = {
                    'command': 'DownloadCsv',
                    'report': FormID,
                    'withImage': '',
                    'withPDF': 'True',
                    'withExcel': 'True',
                    'withPDFLayer': '',
                    'encoding': '65001'

                }
                response = session.post(API_URL, data=Doc_Params_4)
                with open(f'{path}\\{counter}_Downloaded_{FormID}.zip', 'wb') as f:
                    f.write(response.content)
                # print("Status: Downloaded")
                counter += 1
        #logout from conmas manager
        LogoutResponse = session.post(f"{API_URL}?command=Logout")
        # print("\n==========End===========\n") #debug only
        print("Total Form: " + str(counter))
    else: 
        print("Login failed!")