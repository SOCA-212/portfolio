import os
import urllib.parse
from dotenv import load_dotenv
from sqlalchemy import types, create_engine
from datetime import timedelta
import win32file, win32con


def is_file_locked(file_path):
    """Check if the Excel file is locked by trying to open it in exclusive mode."""
    try:
        with open(file_path, "r+b") as f:
            pass  # File is accessible
        return False  # Not locked
    except IOError:
        return True  # Locked by another process
    
def lock_file(file_path):
    """Fully lock the file to prevent other processes from accessing it."""
    file_handle = win32file.CreateFile(
        file_path,
        win32con.GENERIC_READ | win32con.GENERIC_WRITE,  # Allow read & write
        0,  # Exclusive access (no sharing allowed)
        None,
        win32con.OPEN_EXISTING,
        0,
        None
    )
    return file_handle

def unlock_file(file_handle):
    """Unlock and close the file."""
    win32file.CloseHandle(file_handle)

class DB_CONNECTION:

    load_dotenv()

    driver = os.getenv('DB_DRIVER')
    server = os.getenv('DB_SERVER')
    database = os.getenv('DB_DATABASE')
    username = os.getenv('DB_USERNAME')
    password = os.getenv('DB_PASSWORD')

    CONNECTION_STR = f'''DRIVER={{{driver}}};
                        SERVER={server};
                        DATABASE={database};
                        UID={username};
                        PWD={{{password}}}'''
    
    username = urllib.parse.quote_plus(username)
    password = urllib.parse.quote_plus(password)

    SQLALCHEMY_CONNECTION_STR = f"mssql+pyodbc://{username}:{password}@{server}/{database}?driver={driver}"
ENGINE = create_engine(DB_CONNECTION.SQLALCHEMY_CONNECTION_STR)

class FORMULA:

    FILE_NAME = 'MASTERDATA1.xlsx'
    SHEET_NAME = 'Masterdata1'
    USECOLS = 'A:BA'
    SKIPROWS = 5
    MIN_ROW = 6
    MAX_COL = 54

    DICT = {
        'PDID': 2,
        'MATCode': 0,
        'Norm': 4
    }

    DTYPE = {DICT['PDID']: str}

    MAX_MAT_NUM = 9
    MAT_INDEX_MATRIX = {
                            'MATCode': [8 + 5*i for i in range(0, MAX_MAT_NUM)],
                            'ERPMATCode': [9 + 5*i for i in range(0, MAX_MAT_NUM)],
                            'MATName': [10 + 5*i for i in range(0, MAX_MAT_NUM)],
                            'LineUnit': [11 + 5*i for i in range(0, MAX_MAT_NUM)],
                            'Norm': [12 + 5*i for i in range(0, MAX_MAT_NUM)]
    }
    
ROUNDED_NUM = 2

class PLAN:

    FILE_NAME_STRUCTURE = r'KHSX-(\d{6}-\d{2})\.xlsx'
    SHEET_NAME = 'Total'
    USECOLS = 'A:I'
    SKIPROWS = 5
    MIN_ROW = 6
    MAX_COL = 9

    DICT = {
        'ERPTPRUCode': 0,
        'TPRUCode': 1,
        'PDID': 2,
        'PartNo': 3,
        'LotNo': 4,
        'Customer': 5,
        'Machine': 6,
        'Step': 7,
        'PlanQty': 8
    }

    DTYPE = {
        DICT['ERPTPRUCode']: str,
        DICT['TPRUCode']: str,
        DICT['PDID']: str,
        DICT['PartNo']: str,
        DICT['LotNo']: str,
        DICT['Customer']: str,
        DICT['Machine']: str,
        DICT['Step']: str,
        DICT['PlanQty']: float
    }

class MasterLot:

    DB_NAME = 'tblMasterLot'
    TEMP_DB_NAME = 'tblMasterLotTemp'
    PRINTING_DB_NAME = 'tblMasterLotPrinting'

    DICT = {
    'LotNo': 0,
    'LotQR': 1,
    'PlanCode': 2,
    'TPRUCode': 3,
    'ERPTPRUCode': 4,
    'PDID': 5,
    'PartNo': 6,
    'Customer': 7,
    'Machine': 8,
    'Step': 9,
    'PlanQty': 10
    }
    
    DTYPE = {
            'LotNo': types.String(),
            'LotQR': types.LargeBinary(),
            'PlanCode': types.String(),
            'TPRUCode': types.String(),
            'ERPTPRUCode': types.String(),
            'PDID': types.String(),
            'PartNo': types.String(),
            'Customer': types.String(),
            'Machine': types.String(),
            'Step': types.String(),
            'PlanQty': types.Float()
    }
    
class MATByLot:

    DB_NAME = 'tblMATByLot'
    PRINTING_DB_NAME = 'tblMATByLotPrinting'

    DICT = {
        'LotNo': 0,
        'PlanCode': 1,
        'MATCode': 2,
        'ERPMATCode': 3,
        'MATName': 4,
        'LineUnit': 5,
        'PlanQty': 6
    }

    DTYPE = {
        'LotNo': types.String(),
        'PlanCode': types.String(),
        'MATCode': types.String(),
        'ERPMATCode': types.String(),
        'MATName': types.String(),
        'LineUnit': types.String(),
        'PlanQty': types.Float()
    }

class MAT_ON_LINE:
    
    FILE_NAME = '5. MAT on line.xlsx'
    SHEET_NAME = 'Inventory Mat.'
    USECOLS = 'A:I'
    SKIPROWS = 6
    MIN_ROW = 7
    MAX_COL = 9

    DEFAULT_VALUES = {
        'ActualRemaining': 0
    }

    DICT = {
        'No': 0,
        'MATCode': 1,
        'ERPMATCode': 2,
        'MATName': 3,
        'StockUnit': 4,
        'LastRemaining': 5,
        'ActualStockOut': 6,
        'Using': 7,
        'ActualRemaining': 8
    }

    DTYPE = {
        DICT['No']: str,
        DICT['MATCode']: str,
        DICT['ERPMATCode']: str,
        DICT['MATName']: str,
        DICT['StockUnit']: str,
        DICT['LastRemaining']: float,
        DICT['ActualStockOut']: float,
        DICT['Using']: float,
        DICT['ActualRemaining']: float,
    }

    WRITER_USECOLS = 'A:K'
    WRITER_MAX_COL = 11

    WRITER_DICT = {
        'No': 0,
        'MATCode': 1,
        'ERPMATCode': 2,
        'MATName': 3,
        'StockUnit': 4,
        'LastRemaining': 5,
        'ActualStockOut': 6,
        'Using': 7,
        'ActualRemaining': 8,
        'ActualRemainingAsStock': 9,
        'LineUnit': 10
    }

    WRITER_DTYPE = {
        WRITER_DICT['No']: str,
        WRITER_DICT['MATCode']: str,
        WRITER_DICT['ERPMATCode']: str,
        WRITER_DICT['MATName']: str,
        WRITER_DICT['StockUnit']: str,
        WRITER_DICT['LastRemaining']: float,
        WRITER_DICT['ActualStockOut']: float,
        WRITER_DICT['Using']: float,
        WRITER_DICT['ActualRemaining']: float,
        WRITER_DICT['ActualRemainingAsStock']: float,
        WRITER_DICT['LineUnit']: str
    }

    def is_available():
        return False if is_file_locked(DIR_DICT.MAT_ON_LINE) else True

MAT_ATT_DICT = {
    'MATCode': 0,
    'ERPMATCode': 1,
    'MATName': 2,
    'LineUnit': 3,
    'PlanQty': 4
}

class CONVERSION:

    FILE_NAME = '6. Quy đổi.xlsx'
    SHEET_NAME = '6'
    USECOLS = 'A:G'
    SKIPROWS = 3
    MIN_ROW = 4
    MAX_COL = 7

    DEFAULT_VALUES = {
        'Ratio': 1
    }

    DICT = {
        'No': 0,
        'MATCode': 1,
        'ERPMATCode': 2,
        'MATName': 3,
        'LineUnit': 4,
        'StockUnit': 5 ,
        'Ratio': 6
    }
    
    DTYPE = {
        DICT['No']: str,
        DICT['MATCode']: str,
        DICT['ERPMATCode']: str,
        DICT['MATName']: str,
        DICT['LineUnit']: str,
        DICT['StockUnit']: str,
        DICT['Ratio']: float
    }

class M1:

    class FORM:
        pass

    class IREP_FORM:

        CONFIG = {
                    'SheetNum': 5,
                    'SheetRow': 30,
                    'LeastCol': 3,
                    'MostCol': 8,
                    'ClusterStep': 12,
                    'AdvancedDays': timedelta(days=1)
                }
        
        DICT = {
                    'MATCode': 3,
                    'ERPMATCode': 4,
                    'MATName': 5,
                    'StockUnit': 6,
                    'PlanQtyConverted': 7,
                    'ActualRemainingConverted': 8,
                    'RequestApproved': 9,
                    'ActualStockOutApproved': 10,
                    'Difference': 11,
                    'Remark': 12,
                    'Status': 13
                }
    
    class CALCULATE:
        QTY_MASTER_DICT =  {
                                'MATCode': 0,
                                'ERPMATCode': 1,
                                'MATName': 2,
                                'StockUnit': 3,
                                'PlanQtyConverted': 4,
                                'ActualRemainingConverted': 5,
                            }

    class CONFIRM:
        pass

    class UPDATE:
        pass

    class MAT_REQUEST_PROGRESS:

        DICT = {
                    'MATCode': 0,
                    'ERPMATCode': 1,
                    'MATName': 2,
                    'StockUnit': 3,
                    'PlanQtyConverted': 4,
                    'ActualRemainingConverted': 5,
                    'ActualStockOutApproved': 6,
                    'Remark':7,
                    'Status': 8
                }
        
class M3:
    
    class FORM:
        pass
    class IREP_FORM:

        CONFIG = {
            'ClusterStep': 10,
            'MaxMatNum': 10,
            'MessageCluster': 112,
            'Message': 'COMPLETED',
            'AdvancedDays': timedelta(days=1),
        }
        
        LOT_DICT = {
            'LotNo': 0,
            'PartNo': 1,
            'Date': 2,
            'Customer': 3,
            'TPRUCode': 4,
            'PlanQty': 5,
            'PDID': 6,
            'PlanCode': 7,
            'ERPTPRUCode': 8,
            'OPID': 9
        }

        MAT_DICT = {
            'MATCode': 10,
            'ERPMATCode': 11,
            'MATName': 12,
            'LineUnit': 13,
            'PlanQty':14
        }

        ISSUE_DICT = {
            'MATCode': 10,
            'ERPMATCode': 11,
            'MATName': 12,
            'LineUnit': 13,
            'PlanQty':14,
            'IssuedQty': 15,
            'MATStatus': 16,
            'Feedback': 17,
            'MATLotNo': 18,
            'Remark': 19
        }
        MAT_STATUS_DICT = {
            'OK': 'OK',
            'NG': 'NG'
        }

class M4:
    class FORM:
        pass
    class IREP_FORM:

        CONFIG = {
            'MessageCluster': 34,
            'Message': 'COMPLETED',
            'AdvancedDays': timedelta(days=1)

        }

        LOT_DICT = {
            'LotNo': 0,
            'PartNo': 1,
            'Date': 2,
            'Customer': 3,
            'TPRUCode': 4,
            'PlanQty': 5,
            'PDID': 6,
            'PlanCode': 7,
            'ERPTPRUCode': 8,
            'OPID': 9
        }

        PROCESS_DICT = {
            'Process': 10,
            'Step': 11,
            'Start': 12,
            'End': 13,
            'Rest': 14,
            'OKQty': 15,
            'D1Name': 16,
            'D1Qty': 17,
            'D2Name': 18,
            'D2Qty': 19,
            'D3Name': 20,
            'D3Qty': 21,
            'D4Name': 22,
            'D4Qty': 23,
            'NGQty': 24,
            'TotalQty':25,
            'LastRemaining': 26,
            'LastLotNo': 27,
            'ToStock': 28,
            'BoxQty': 29,
            'NewRemaining': 30
        }

        DICT = {
            'LotNo': 0,
            'PartNo': 1,
            'Date': 2,
            'Customer': 3,
            'TPRUCode': 4,
            'PlanQty': 5,
            'PDID': 6,
            'PlanCode': 7,
            'ERPTPRUCode': 8,
            'OPID': 9,
            'Process': 10,
            'Step': 11,
            'Start': 12,
            'End': 13,
            'Rest': 14,
            'OKQty': 15,
            'D1Name': 16,
            'D1Qty': 17,
            'D2Name': 18,
            'D2Qty': 19,
            'D3Name': 20,
            'D3Qty': 21,
            'D4Name': 22,
            'D4Qty': 23,
            'NGQty': 24,
            'TotalQty':25,
            'LastRemaining': 26,
            'LastLotNo': 27,
            'ToStock': 28,
            'BoxQty': 29,
            'NewRemaining': 30
        }
class M5:
    class FORM:
        pass

    class IREP_FORM:
        CONFIG = {
            'SearchCluster': 14,
            'MessageCluster': 17,
            'Message': 'COMPLETED',
            'AdvancedDays': timedelta(days=1),

        }

        DICT = {
        'Datetime': 0,
        'OPID': 1,
        'ERPTPRUCode': 2,
        'PDID': 3,
        'LotNo': 4,
        'TPRUCode': 5,
        'PartNo': 6,
        'ToStock': 7,
        'BoxQty': 8,
        'Customer': 9,
        'Location': 10,
        'Status': 11,
        'Remark': 12,
        'StockStaff': 13
        }
    
    class IREP_FORM_V2:
        
        CONFIG = {
            'ClusterStep': 14,
            'MaxOrder': 10,
            'CombinedRow': 2,
            'MaxRow': 20,
            'MaxCol': 14,
            'OrderIndex': -3,
            'TotalLotIndex': -2,
            'PreOrderStatusIndex': -1
            
        }

        DICT = {
        'Datetime': 0,
        'OPID': 1,
        'ERPTPRUCode': 2,
        'PDID': 3,
        'LotNo': 4,
        'TPRUCode': 5,
        'PartNo': 6,
        'ToStock': 7,
        'BoxQty': 8,
        'Customer': 9,
        'Location': 10,
        'StockStaff': 11,
        'Remark': 12,
        'Status': 13
        }

class PRODUCTION_RECORD:
    FILE_NAME = 'Production Record.xlsx'
    TEMPLATE_FILE_NAME = '[Template] Production Record.xlsx'
    SHEET_NAME = 'Form 11'
    USECOLS = 'A:Y'
    SKIPROWS = 5
    MIN_ROW = 6
    DICT = {
        'Date': 0,
        'LotNo': 1,
        'TPRUCode': 2,
        'ERPTPRUCode': 3,
        'PDID': 4,
        'PartNo': 5,
        'Process': 6,
        'Step': 7,
        'Start': 8,
        'End': 9,
        'Rest': 10,
        'OPID': 11,
        'OKQty': 12,
        'NGQty': 13,
        'D1Name': 14,
        'D1Qty': 15,
        'D2Name': 16,
        'D2Qty': 17,
        'D3Name': 18,
        'D3Qty': 19,
        'D4Name': 20,
        'D4Qty': 21,
        'LastRemaining': 22,
        'ToStock': 23,
        'NewRemaining': 24
    }
    DTYPE = {

    }

    FOR_INVENTORY_USECOLS = 'E,G,H,N'
    FOR_INVENTORY_DICT = {
        'PDID': 0,
        'Process': 1,
        'Step': 2,
        'NG': 3
    }
    FOR_INVENTORY_DTYPE = {
        FOR_INVENTORY_DICT['PDID']: str,
        FOR_INVENTORY_DICT['Process']: str,
        FOR_INVENTORY_DICT['Step']: str,
        FOR_INVENTORY_DICT['NG']: float
    }

    def is_available(p):
        return False if is_file_locked(p) else True


class TO_STOCK:
    FILE_NAME = 'To Stock.xlsx'
    TEMPLATE_FILE_NAME = '[Template] To Stock.xlsx'
    SHEET_NAME = 'Sheet1'
    USECOLS = 'A:P'
    SKIPROWS = 6
    MIN_ROW = 7
    DICT = {
        'Datetime': 0,
        'TPRUCode': 1,
        'ERPTPRUCode': 2,
        'PDID': 3,
        'PartNo': 4,
        'LotNo': 5,
        'OPID': 6,
        'OKQty': 7,
        'ToStock': 8,
        'NewRemaining': 9,
        'BoxQty': 10,
        'Customer': 11,
        'Location': 12,
        'StockStaff': 13,
        'Remark': 14,
        'Status': 15
    }

    DTYPE = {
        DICT['Datetime']: str,
        DICT['TPRUCode']: str,
        DICT['ERPTPRUCode']: str,
        DICT['PDID']: str,
        DICT['PartNo']: str,
        DICT['LotNo']: str,
        DICT['OPID']: str,
        DICT['OKQty']: float,
        DICT['ToStock']: float,
        DICT['NewRemaining']: float,
        DICT['BoxQty']: float,
        DICT['Customer']: str,
        DICT['Location']: str,
        DICT['StockStaff']: str,
        DICT['Remark']: str,
        DICT['Status']: str

    }

    FOR_INVENTORY_USECOLS = 'D,H,P'

    FOR_INVENTORY_DICT = {
        'PDID': 0,
        'OKQty': 1,
        'Status': 2
    }

    FOR_INVENTORY_DTYPE = {
        FOR_INVENTORY_DICT['PDID']: str,
        FOR_INVENTORY_DICT['OKQty']: float,
        FOR_INVENTORY_DICT['Status']: str,
    }

    def is_available(p):
        return False if is_file_locked(p) else True

class TPRU_ON_LINE:
    FILE_NAME = '13. TPRU_ON_LINE.xlsx'
    SHEET_NAME = 'Form 13'
    USECOLS = 'A:K'
    SKIPROWS = 7
    MIN_ROW = 8
    MAX_COL = 11

    DEFAULT_VALUES = {
        
    }

    DICT = {
        'No': 0,
        'TPRUCode': 1,
        'ERPTPRUCode': 2,
        'PDID': 3,
        'PartNo': 4,
        'LastRemaining': 5,
        'LastLotNo': 6,
        'OKQty': 7,
        'ToStock': 8,
        'NewRemaining': 9,
        'NewLotNo': 10
    }

    DTYPE = {
        DICT['No']: str,
        DICT['TPRUCode']: str,
        DICT['ERPTPRUCode']: str,
        DICT['PDID']: str,
        DICT['PartNo']: str,
        DICT['LastRemaining']: float,
        DICT['LastLotNo']: str,
        DICT['OKQty']: float,
        DICT['ToStock']: float,
        DICT['NewRemaining']: float,
        DICT['NewLotNo']: str,
    }

    def is_available():
        return False if is_file_locked(DIR_DICT.TPRU_ON_LINE) else True



class ToStockPending:
    DB_NAME = 'tblToStockPending'

    DICT = {
        'Datetime': 0,
        'TPRUCode': 1,
        'ERPTPRUCode': 2,
        'PDID': 3,
        'PartNo': 4,
        'LotNo': 5,
        'OPID': 6,
        'OKQty': 7,
        'ToStock': 8,
        'NewRemaining': 9,
        'BoxQty': 10,
        'Customer': 11,
        'Location': 12,
        'StockStaff': 13,
        'Remark': 14,
        'Status': 15

    }

    DTYPE = {
        'Datetime': types.DateTime(),
        'TPRUCode': types.String(),
        'ERPTPRUCode': types.String(),
        'PDID': types.String(),
        'PartNo': types.String(),
        'LotNo': types.String(),
        'OPID': types.String(),
        'OKQty': types.Float(),
        'ToStock': types.Float(),
        'NewRemaining': types.Float(),
        'BoxQty': types.Integer(),
        'Customer': types.String(),
        'Location': types.String(),
        'StockStaff': types.String(),
        'Remark': types.String(),
        'Status': types.String()
    }

class PlanPicking:

    DB_NAME = 'tblPlanPicking'

    DICT = {
        'PlanCode': 0,
        'Status': 1,
        'InitialDate': 2,
        'CompletedDate':3
    }

class MasterMATRequest:

    # DB_NAME = 'tblMasterMATRequest'
    TEMP_DB_NAME = 'tblMasterMATRequestTemp'

    DICT = {
    'PlanCode': 0,
    'MATCode': 1,
    'PlanQtyConverted': 2,
    'ActualRemainingConverted': 3,
    'ActualStockOutApproved': 4,
    'Remark': 5,
    'Status': 6
    }

    DTYPE = {
        DICT['PlanCode'] : types.String(),
        DICT['MATCode'] : types.String(),
        DICT['PlanQtyConverted'] : types.Float(),
        DICT['ActualRemainingConverted'] : types.Float(),
        DICT['ActualStockOutApproved'] : types.Float(),
        DICT['Remark'] : types.String(),
        DICT['Status'] : types.String()
    }

class MAT_ISSUING:

    # DB_NAME = 'tblMATIssue'
    TEMPLATE_FILE_NAME = '[Template] MAT Issuing.xlsx'

    SHEET_NAME = 'Form 9'
    USECOLS = 'A:Q'
    SKIPROWS = 5
    MIN_ROW = 6

    DICT = {
        'Date': 0,
        'LotNo': 1,
        'PlanCode': 2,
        'TPRUCode': 3,
        'ERPTPRUCode': 4,
        'PDID': 5,
        'PartNo': 6,
        'TPRUPlanQty': 7,
        'MATCode': 8,
        'ERPMATCode': 9,
        'MATName': 10,
        'LineUnit': 11,
        'MATPlanQty': 12,
        'IssuedQty': 13,
        'MATLotNo': 14,
        'OPID': 15,
        'Remark': 16
    }

    DTYPE = {
        DICT['Date']: str,
        DICT['LotNo']: str,
        DICT['PlanCode']: str,
        DICT['TPRUCode']: str,
        DICT['ERPTPRUCode']: str,
        DICT['PDID']: str,
        DICT['PartNo']: str,
        DICT['TPRUPlanQty']: float,
        DICT['MATCode']: str,
        DICT['ERPMATCode']: str,
        DICT['MATName']: str,
        DICT['LineUnit']: str,
        DICT['MATPlanQty']: float,
        DICT['IssuedQty']: float,
        DICT['MATLotNo']: str,
        DICT['OPID']: str,
        DICT['Remark']: str
    }

    def is_available(p):
        return False if is_file_locked(p) else True

class MATIssueProgress:

    DB_NAME = 'tblMATIssueProgress'

    DICT = {
        'PlanCode': 0,
        'LotNo': 1,
        'MATCode': 2,
        'LineUnit': 3,
        'PlanQty': 4,
        'IssuedQty': 5,
        'Status': 6
    }

    DTYPE = {
        'PlanCode': types.String(),
        'LotNo': types.String(),
        'MATCode': types.String(),
        'LineUnit': types.String(),
        'PlanQty': types.Float(),
        'IssuedQty': types.Float(),
        'Status': types.String()
    }

class LotProgress:
    DB_LIST = {
        'M1': 'tblM1LotProgress',
        'M2': 'tblM2LotProgress',
        'M3': 'tblM3LotProgress',
        'M4': 'tblM4LotProgress'
    }

    DICT = {
        'LotNo': 0,
        'PlanCode': 1,
        'Initiation': 2,
        'Completion': 3
    }
    PROCESS_LIST = {
        'M1': 0,
        'M2': 1,
        'M3': 2,
        'M4': 3
    }

class MAT_REQUEST:

    TEMPLATE_FILE_NAME = '[Template] MAT Request.xlsx'

    SHEET_NAME = 'Sheet1'
    USECOLS = 'A:H'
    # USECOLS = 'A:K'
    SKIPROWS = 5
    MIN_ROW = 6

    # DICT = {
    #     'Date': 0,
    #     'PlanCode': 1,
    #     'MATCode': 2,
    #     'PlanQtyConverted': 3,
    #     'ActualRemainingConverted': 4,
    #     'ActualStockOutApproved': 5,
    #     'Remark': 6,
    #     'Status': 7
    # }
    # DTYPE = {
    #     DICT['Date']: str,
    #     DICT['PlanCode']: str,
    #     DICT['MATCode']: str,
    #     DICT['PlanQtyConverted']: float,
    #     DICT['ActualRemainingConverted']: float,
    #     DICT['ActualStockOutApproved']: float,
    #     DICT['Remark']: str,
    #     DICT['Status']: str
    # }

    DICT = {
        'Date': 0,
        'PlanCode': 1,
        'MATCode': 2,
        'ERPMATCode': 3,
        'MATName': 4,
        'StockUnit': 5,
        'PlanQtyConverted': 6,
        'ActualRemainingConverted': 7,
        'ActualStockOutApproved': 8,
        'Remark': 9,
        'Status': 10
    }
    DTYPE = {
        DICT['Date']: str,
        DICT['PlanCode']: str,
        DICT['MATCode']: str,
        DICT['ERPMATCode']: str,
        DICT['MATName']: str,
        DICT['StockUnit']: str,
        DICT['PlanQtyConverted']: float,
        DICT['ActualRemainingConverted']: float,
        DICT['ActualStockOutApproved']: float,
        DICT['Remark']: str,
        DICT['Status']: str
    }
    def is_available(p):
        return False if is_file_locked(p) else True
class DIR_DICT:


    HOME = 'D:\\IVC_DATA\\Production\\Sealing\\'
    #
    TEMP = os.path.join(HOME, 'Temp\\')    

    #0
    PLAN = os.path.join(HOME, '0. KHSX-production plan\\') #<==
    #1
    MAT_REQUEST_ROOT = os.path.join(HOME, '1. M1-MAT request\\') #<==
    MAT_REQUEST_TEMPLATE = os.path.join(MAT_REQUEST_ROOT, 'Template\\', MAT_REQUEST.TEMPLATE_FILE_NAME)
    #3
    MAT_ISSUING_ROOT = os.path.join(HOME, '3. M3-Mat issuing\\') #<==
    MAT_ISSUING_TEMPLATE = os.path.join(MAT_ISSUING_ROOT, 'Template\\', MAT_ISSUING.TEMPLATE_FILE_NAME)
    #4
    PRODUCTION_ROOT = os.path.join(HOME, '4. M4-Production record\\') #<==
    PRODUCTION_RECORD_TEMPLATE = os.path.join(PRODUCTION_ROOT, 'Template\\', PRODUCTION_RECORD.TEMPLATE_FILE_NAME)
    #5
    TO_STOCK_ROOT = os.path.join(HOME, '5. M5-To stock\\') #<==
    TO_STOCK_TEMPLATE = os.path.join(TO_STOCK_ROOT, 'Template\\', TO_STOCK.TEMPLATE_FILE_NAME)
    #6
    TPRU_ON_LINE = os.path.join(HOME, '6. M6-Inventory Final', TPRU_ON_LINE.FILE_NAME) #<==
    MAT_ON_LINE = os.path.join(HOME, '6. M6-Inventory Final', MAT_ON_LINE.FILE_NAME) #<==
    CONVERSION = os.path.join(HOME, '6. M6-Inventory Final', CONVERSION.FILE_NAME) #<==
    #7
    FORMULA = os.path.join(HOME, '7. Master data 1 2', FORMULA.FILE_NAME) #<==
