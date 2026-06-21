import requests
import xml.etree.ElementTree as ET

StatusCodeLookup = {
    '00000': 'Success',
    '10000': 'Record Error',
    '10010': 'Format Error',
    '10020': 'Database Error',
    '10030': 'File Open Error',
    '10040': 'File Read Error',
    '10050': 'CSV Error',
    '10060': 'Data Not Found',
    '10070': 'Exclusive Error',
    '11000': 'Field Error (columnName)',
    '11010': 'No Value Error (columnName)',
    '11020': 'Input Error (columnName)',
    '11030': 'Numeric Error (columnName)',
    '11040': 'DateTime Error (columnName)'
    }

path = "C:\\Users\\V2122\\OneDrive - KDDI Viet Nam\\Desktop\\Project\\[EKI] i-reporter\\EKI_document_Download\\Test Environment\\downloadedForm" #change your path according to your enviornment

API_URL = "https://irdtbr3a9d.conmas-i-reporter.com/ConMasAPI5Z47AC/Rests/APIExecute.aspx"

Login_Params = {
    'command': 'Login',
    'user': 'conmasadmin',
    'password': 'QUXQQUQP'
}

with requests.Session() as session:
    LoginResponse = session.post(API_URL, data=Login_Params)
    root = ET.fromstring(LoginResponse.text)
    
    if root[0][0].text == '0': #if loggin sucessfully
        # print("Login sucessfully!")
        #Form ID Parameter
        Doc_Params_1 = {
            'command' : 'GetDefinitionList',
            'labelId' : - 9,
            'itemTargetLabel': '',
            'itemTargetSheet': '',
            'itemTargetSet': '',
            'itemTargerBook': '',
            'publicStatus': '2',
            'word': '',
            'wordTargetName':'',
            'wordTargetRemarks': '',
            'History':'',
            'urlSchemeMode': 2,
            'systemKey1':'',
            'systemKey2':'',
            'systemKey3':'',
            'systemKey4':'',
            'systemKey5':''
        }

        #get Form list
        DocIDList_Response = session.get(API_URL, data=Doc_Params_1)
        Forms=ET.fromstring(DocIDList_Response.content)
        # Forms[0][0][1].text
        items = Forms[0].findall('item')
        
        FormIDListStr = ''

        # Download Forms
        counter = 0
        for item in items:
            if item.find('type').text != '0' :
                FormID = item.find('itemId').text
                FormName = item.find('name').text
                # print (f"Downloading: FormID: {FormID}, Form Name: {FormName}")

                FormIDListStr = FormIDListStr + FormID + ','
                #Download Document API Param
                
                #Document ID Parameter
                Doc_Params_4 = {
                    'command': 'DownloadReport',
                    'definition': FormID,
                    'report': '',
                    'labelId': '',
                    'publicStatus': '2',
                    'editStatus': '4',
                    'reportName': '',
                    'remarks': '',
                    'value': '',
                    'registUser': '',
                    'registTimeFrom': '',
                    'registTimeTo': '',
                    'updateUser': '',
                    'updateTimeFrom': '', #'2023/07/17 00:00'
                    'updateTimeTo': '', #'2023/07/17 22:00'
                    'deleted': '0',

                    'withImage': 'true',
                    'withPDF': 'true',
                    'withExcel': 'true',
                    'withPDFLayer': 'false',
                    'withClusterDetails': 'false',

                    'encoding': '65001',
                    'isCopySheetOutput': 'false',
                    'layoutType': '0',
                    'isAllRevision': '0',
                    'startIndex': '0',
                    'executeCount': '100',
                    'isReportCurrent': '0'
                }
                # response = session.post(API_URL, data=Doc_Params_4)
                # with open(f'{path}\\{counter}_Downloaded_{FormID}_{FormName}.zip','wb') as f:
                #     f.write(response.content)
                # print("Status: Downloaded")
                # counter += 1
        FormIDListStr = FormIDListStr[:-1]        
        #logout from conmas manager
        LogoutResponse = session.post(f"{API_URL}?command=Logout")
        # print("\n==========End===========\n") #debug only
        # print("Total Form: " + str(counter))
        print(FormIDListStr)
    else: 
        print("Login failed!")