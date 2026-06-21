import requests
import xml.etree.ElementTree as ET
from datetime import datetime as dt
import os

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

path = "Z:\\Project\\EKI. irep backup\\Download" #change your path according to your enviornment

API_URL = "http://172.16.16.140/ConMasAPI/Rests/APIExecute.aspx"

Login_Params = {
    'command': 'Login',
    'user': 'conmasadmin',
    'password': 'conmasadmin'
}

with requests.Session() as session:

    LoginResponse = session.post(API_URL, data=Login_Params)
    root = ET.fromstring(LoginResponse.text)
    log_path = os.path.join("Z:\\Project\\EKI. irep backup\\", 'Download_Log\\', dt.now().strftime('%y-%b-%d %Hh%Mm%Ss'), 'download_log.txt')
    log_stream = open("C:\\New folder\\Text Document.txt", mode='w+')
    
    if root[0][0].text == '0': #if loggin sucessfully
        s = "Login sucessfully!"
        log_stream.write(s)
        print(s)
        #Form ID Parameter
        Doc_Params_1 = {
            'command' : 'GetDefinitionList',
            'labelId' : '-9',
            'itemTargetLabel': '',
            'itemTargetSheet': '',
            'itemTargetSet': '',
            'itemTargerBook': '',
            'publicStatus': '',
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

        total_size = 0

        # Download Forms
        counter = 0
        for item in items:
            if item.find('type').text != '0' :
                FormID = item.find('itemId').text
                FormName = item.find('name').text

                start_time = dt.now()
                #Download Document API Param
                
                #Document ID Parameter
                Doc_Params_4 = {
                    'command': 'DownloadReport',
                    'definition': FormID,
                    'report': '',
                    'labelId': '',
                    'publicStatus': '',
                    'editStatus': '',
                    'reportName': '',
                    'remarks': '',
                    'value': '',
                    'registUser': '',
                    'registTimeFrom': '',
                    'registTimeTo': '',
                    'updateUser': '',
                    'updateTimeFrom': '',
                    'updateTimeTo': '',
                    'deleted': '0',

                    'withImage': 'false',
                    'withPDF': 'true',
                    'withExcel': 'false',
                    'withPDFLayer': 'false',
                    'withClusterDetails': 'false',

                    'encoding': '65001',
                    'isCopySheetOutput': 'false',
                    'layoutType': '0',
                    'isAllRevision': '0',
                    'startIndex': '',
                    'executeCount': '', 
                    'isReportCurrent': '1' 
                }
                s = 'Timestamp: ' + dt.now().strftime('%y-%b-%d %H:%M:%S')
                log_stream.write(s)
                print(s)
                s = f"[FormID: {FormID}] - [Form Name: {FormName}] - Downloading now ... "
                log_stream.write(s)
                print(s)
                response = session.post(API_URL, data=Doc_Params_4)
                content_size = len(response.content)/(2**20)
                total_size += content_size
                with open(f'{path}\\{counter}_Downloaded_{FormID}_{FormName}.zip','wb') as f:
                    f.write(response.content)
                s = "     Status: Downloaded"
                log_stream.write(s)
                print(s)
                s = "     Size: " + str(content_size) + 'MB'
                log_stream.write(s)
                print(s)
                end_time = dt.now()

                s = '     Start time: ' + start_time.strftime('%y-%b-%d %H:%M:%S')
                log_stream.write(s)
                print(s)
                s = '     End time: ' + end_time.strftime('%y-%b-%d %H:%M:%S')
                log_stream.write(s)
                print('     End time: ', end_time.strftime('%y-%b-%d %H:%M:%S'))
                duration = end_time - start_time
                s = '     Duration: ' + str(duration) + '(h:m:s.ms)'
                log_stream.write(s)
                print(s)
                counter += 1
        #logout from conmas manager
        LogoutResponse = session.post(f"{API_URL}?command=Logout")
        s = "\n==========End===========\n"
        log_stream.write(s)
        print(s) #debug only
        s = "Total Form" + counter + 'Total size: ' + total_size + 'MB'
        print(s)
    else:
        s = "Login failed!"
        log_stream.write(s)
        print(s)

    log_stream.close()