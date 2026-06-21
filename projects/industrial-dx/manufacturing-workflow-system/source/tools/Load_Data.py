from defInv import *
import pandas as pd
from CException import *


class LoadData():
    def __init__(self):
        pass

    def plan(plan_path):
        plan_columns = [key for key in PLAN.DICT.keys()]
        try:
            plan_df = pd.read_excel(plan_path, sheet_name=PLAN.SHEET_NAME, header=None, usecols=PLAN.USECOLS, skiprows=PLAN.SKIPROWS, dtype=PLAN.DTYPE)
        except Exception as e:
            raise Exception('LoadData/ ', 'Failed to read Plan file/ ', e)

        plan_df.dropna(how='all', inplace = True)
        # plan_df.fillna(0, inplace = True)
        plan_df.columns = plan_columns
        return plan_df
    
    def mat_on_line():
        mat_on_line_columns = [key for key in MAT_ON_LINE.DICT.keys()]
        try:
            mat_on_line_df = pd.read_excel(DIR_DICT.MAT_ON_LINE, sheet_name=MAT_ON_LINE.SHEET_NAME, header=None, usecols=MAT_ON_LINE.USECOLS, skiprows=MAT_ON_LINE.SKIPROWS, dtype=MAT_ON_LINE.DTYPE)
        except Exception as e:
            raise Exception('LoadData/ ', 'Failed to read MAT on line file/ ', e)
        mat_on_line_df.dropna(how='all', inplace = True)
        mat_on_line_df.fillna(0, inplace = True)
        mat_on_line_df.columns = mat_on_line_columns
        mat_on_line_df['MATCode'] = mat_on_line_df['MATCode'].str.replace(' ', '', regex = True)
        return mat_on_line_df
    
    def conversion():
        conversion_columns = [key for key in CONVERSION.DICT.keys()]
        try:
            conversion_df = pd.read_excel(DIR_DICT.CONVERSION, sheet_name=CONVERSION.SHEET_NAME, header=None, skiprows=CONVERSION.SKIPROWS, usecols=CONVERSION.USECOLS, dtype=CONVERSION.DTYPE)
        except Exception as e:
            raise Exception('LoadData/ ', 'Failed to read Conversion file/ ', e)
        conversion_df.dropna(how='all', inplace = True)
        conversion_df.fillna(1, inplace = True)
        conversion_df.columns = conversion_columns
        conversion_df['MATCode'] = conversion_df['MATCode'].str.replace(' ', '', regex = True)

        return conversion_df
    
    def TPRU_on_line():
        tpru_on_line_columns = [key for key in TPRU_ON_LINE.DICT.keys()]
        try:
            tpru_on_line_df  = pd.read_excel(DIR_DICT.TPRU_ON_LINE, sheet_name=TPRU_ON_LINE.SHEET_NAME, header=None, skiprows=TPRU_ON_LINE.SKIPROWS, usecols=TPRU_ON_LINE.USECOLS, dtype=TPRU_ON_LINE.DTYPE)
        except Exception:
            raise FileAccessException('Failed to read TPRU on line file')
        tpru_on_line_df.dropna(how='all', inplace = True)
        tpru_on_line_df.fillna(0, inplace = True)
        tpru_on_line_df.columns = tpru_on_line_columns
        tpru_on_line_df['PDID'] = tpru_on_line_df['PDID'].str.replace(' ', '', regex = True)
        return tpru_on_line_df
    
    def OK(OK_path):
        columns = [key for key in TO_STOCK.FOR_INVENTORY_DICT.keys()]
        try:
            OK_df = pd.read_excel(OK_path, sheet_name=TO_STOCK.SHEET_NAME, header=None, skiprows=TO_STOCK.SKIPROWS, usecols=TO_STOCK.FOR_INVENTORY_USECOLS, dtype=TO_STOCK.FOR_INVENTORY_DTYPE)
        except Exception as e:
            raise Exception('LoadData/ ', 'Failed to read TO_STOCK file/ ', e)
        OK_df.dropna(how='all', inplace = True)
        OK_df.fillna(0, inplace = True)
        OK_df.columns = columns
        return OK_df
    
    def NG(NG_path):
        columns = [key for key in PRODUCTION_RECORD.FOR_INVENTORY_DICT.keys()]
        try:
            NG_df = pd.read_excel(NG_path, sheet_name=PRODUCTION_RECORD.SHEET_NAME, header=None, skiprows=PRODUCTION_RECORD.SKIPROWS, usecols=PRODUCTION_RECORD.FOR_INVENTORY_USECOLS, dtype=PRODUCTION_RECORD.FOR_INVENTORY_DTYPE)
        except Exception as e:
            raise Exception('LoadData/ ', 'Failed to read PRODUCTION_RECORD file/ ', e)
        NG_df.dropna(how='all', inplace = True)
        NG_df.fillna(0, inplace = True)
        NG_df.columns = columns
        return NG_df