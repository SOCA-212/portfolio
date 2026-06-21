from defInv import *
import pyodbc
import pandas as pd
from CException import *
import shutil
from datetime import datetime
from Module_Status import *
from CLot import *

class CM3(Lot):

    def __init__(self, lot_no = '', data = []):
        try:
            if lot_no:
                self.LotNo = lot_no
                self.PlanCode = Lot(LotNo=self.LotNo).PlanCode

            self.LotInfo = {}
            self.mats_df = None
            self.mat_on_line = None
            self.conversion = None
            if data:
                self.get_data(data)
        except Exception as e:
            raise Exception('CM3/ __init__()/ ', e)
    
    def get_data(self, data):
        try:
            for key, value in M3.IREP_FORM.LOT_DICT.items():
                self.LotInfo[key] = data[value]
            self.LotNo = self.LotInfo['LotNo']
            self.PlanCode = self.LotInfo['PlanCode']
            temp = []
            for i in range(10, len(data) - 1, 10):
                if data[i] == '':
                    break
                else:
                    temp.append((data[i], data[i+1], data[i+2], data[i+3], data[i+4], data[i+5], data[i+6], data[i+7], data[i+8], data[i+9]))

            self.mats_df = pd.DataFrame(temp, columns=[key for key in M3.IREP_FORM.ISSUE_DICT.keys()])
        except Exception as e:
            raise Exception('Failed to get_data()' , e)
        
    def check_form_status(self, form_status = ''):
        if form_status == 'COMPLETED':
            raise Exception('This Form is already completed.\nPlease create a new one.')

    def load_lot(self):
        try:
            result = []
            query = f"SELECT * from {MasterLot.DB_NAME} WHERE LotNo = '{self.LotNo}'"
            lot_df = pd.read_sql(query, con=ENGINE)
            if lot_df.empty:
                raise Exception('This LotNo is invalid.')
            
            lot_columns = [key for key in MasterLot.DICT.keys() if key not in ['LotQR', 'Machine', 'Step']]
            lot_df = lot_df[lot_columns]

            # lot_df.to_excel(DIR_DICT.TEMP+'lot_df.xlsx', index=False)

            self.PlanCode = lot_df.at[0, 'PlanCode']
            for key in (k for k in M3.IREP_FORM.LOT_DICT.keys() if k not in ['Date', 'OPID']):
                result.append({"item": "","sheet":  1,"cluster": M3.IREP_FORM.LOT_DICT[key],"type": "string","value" : str(lot_df.at[0, key])})
        
            query = f"SELECT * from {MATByLot.DB_NAME} WHERE LotNo = '{self.LotNo}'"
            mats_df = pd.read_sql(query, con=ENGINE)
            columns = [key for key in MATByLot.DICT.keys() if key not in ['PlanCode', 'LotNo']]
            mats_df = mats_df[columns]

            # mats_df.to_excel(DIR_DICT.TEMP+'mats_df.xlsx', index=False)
            mat_num = len(mats_df)
            
            for row in range (0, M3.IREP_FORM.CONFIG['MaxMatNum']):
                for key in M3.IREP_FORM.ISSUE_DICT.keys():
                    if (row + 1) <= mat_num and key in M3.IREP_FORM.MAT_DICT.keys():
                    #     if key in M3.IREP_FORM.MAT_DICT.keys():
                    #         result.append({"item": "","sheet":  1,"cluster":  M3.IREP_FORM.MAT_DICT[key] + row * M3.IREP_FORM.CONFIG['ClusterStep'], "type": "string","value" : str(mats_df.at[row, key])})
                    #     else:
                    #         result.append({"item": "","sheet":  1,"cluster": M3.IREP_FORM.ISSUE_DICT[key] + row * M3.IREP_FORM.CONFIG['ClusterStep'],"type": "string","value" : ''})
                    # else:
                    #     result.append({"item": "","sheet":  1,"cluster": M3.IREP_FORM.ISSUE_DICT[key] + row * M3.IREP_FORM.CONFIG['ClusterStep'],"type": "string","value" : ''})
                        result.append({"item": "","sheet":  1,"cluster":  M3.IREP_FORM.MAT_DICT[key] + row * M3.IREP_FORM.CONFIG['ClusterStep'], "type": "string","value" : str(mats_df.at[row, key])})
                    else:
                        result.append({"item": "","sheet":  1,"cluster": M3.IREP_FORM.ISSUE_DICT[key] + row * M3.IREP_FORM.CONFIG['ClusterStep'],"type": "string","value" : ''})
            return result
        except Exception as e:
            raise Exception('Failed to load_data()/ ' , e)
    
    def check_prerequisites(self):
        # Check if M1 done

        if not check_lot_status('M1', self.LotNo):
            raise Exception('PlanCode: ' + self.LotInfo['PlanCode'] +' LotNo: ' + self.LotNo + ' not completed picking at M1 yet.')
        # Check if lot already finished issuing MAT

        with pyodbc.connect(DB_CONNECTION.CONNECTION_STR) as conn:
            query = f"SELECT * FROM {LotProgress.DB_LIST['M3']} WHERE LotNo = '{self.LotNo}' AND Completion IS NOT NULL"
            if len(pd.read_sql(query, conn)) == 1:
                raise Exception('PlanCode: ' + self.LotInfo['PlanCode'] +' LotNo: ' + self.LotNo + ' is issued already. Cannot re-issue.')
            
        # Check if issuing MAT not completed

        if any(element in [M3.IREP_FORM.MAT_STATUS_DICT['NG'], ''] for element in self.mats_df['MATStatus'].values):
            raise Exception('Not received all MAT(s) yet.')
    
    def prepare_data(self):
        # Prepare for update
        # Combined LotInfo into mats_df

        self.mats_df[['Date', 'LotNo', 'PlanCode', 'TPRUCode', 'ERPTPRUCode', 'PDID', 'PartNo', 'TPRUPlanQty', 'OPID']] =  \
            [str(datetime.now()), self.LotNo, self.LotInfo['PlanCode'], self.LotInfo['TPRUCode'], self.LotInfo['ERPTPRUCode'], self.LotInfo['PDID'], self.LotInfo['PartNo'], self.LotInfo['PlanQty'], self.LotInfo['OPID']]

        conversion_columns = [key for key in CONVERSION.DICT.keys()]
        try:
            conversion_df = pd.read_excel(DIR_DICT.CONVERSION, sheet_name=CONVERSION.SHEET_NAME, header=None, skiprows=CONVERSION.SKIPROWS, usecols=CONVERSION.USECOLS, dtype=CONVERSION.DTYPE)
        except Exception:
            raise FileAccessException('Failed to read Conversion file')
        conversion_df.dropna(how='all', inplace = True)
        conversion_df.columns = conversion_columns
        conversion_selected_df = conversion_df[['MATCode', 'LineUnit', 'StockUnit', 'Ratio']]
        conversion_selected_df.fillna(1, inplace = True)

        mat_on_line_columns = [key for key in MAT_ON_LINE.WRITER_DICT.keys()]

        self.original_mtime = os.path.getmtime(DIR_DICT.MAT_ON_LINE)

        try:
            mat_on_line_df  = pd.read_excel(DIR_DICT.MAT_ON_LINE, sheet_name=MAT_ON_LINE.SHEET_NAME, header=None, skiprows=MAT_ON_LINE.SKIPROWS, usecols=MAT_ON_LINE.WRITER_USECOLS, dtype=MAT_ON_LINE.WRITER_DTYPE)
        except Exception:
            raise FileAccessException('Failed to read MAT on line file')
        mat_on_line_df.dropna(how='all', inplace = True)
        mat_on_line_df.columns = mat_on_line_columns
        mat_on_line_df.fillna(0, inplace = True)

        self.mat_on_line, self.conversion = mat_on_line_df, conversion_df
        return self.mat_on_line, self.conversion
    
    def update_mat_on_line(self):

        for_update_df = self.mats_df[['MATCode', 'IssuedQty']].copy()

        try:
            file_path = DIR_DICT.MAT_ON_LINE
            temp_file = datetime.now().strftime('%y%m%d%H%M%S%f') + '_M3_update_MAT_ON_LINE.xlsx'

            shutil.copy2(file_path, temp_file)

            if self.original_mtime != os.path.getmtime(file_path):
                raise Exception('MAT_ON_LINE has just been modified before processing.\nPlease try again.')
            
            file_handle = lock_file(file_path)

            merged_df = pd.merge(self.mat_on_line, for_update_df.merge(self.conversion, on='MATCode', how='inner'), on='MATCode', how='right')

            merged_df.drop_duplicates(subset='MATCode', inplace=True)
            merged_df['IssuedQty'] = pd.to_numeric(merged_df['IssuedQty'], errors='coerce')
            merged_df.fillna(0, inplace = True)

            merged_df['Using'] = merged_df['Using'] + merged_df['IssuedQty']

            #Need to convert Using from PD to Stock
            # merged_df['ActualRemaining'] = merged_df['LastRemaining'] + merged_df['ActualStockOut'] - merged_df['Using']
            merged_df['ActualRemaining'] = merged_df['LastRemaining'] + merged_df['ActualStockOut'] - (merged_df['Using']/merged_df['Ratio']).round(ROUNDED_NUM)

            merged_df['ActualRemaining'] = merged_df['ActualRemaining'].clip(lower=0)
            merged_df['ActualRemainingAsStock'] = (merged_df['ActualRemaining'] * merged_df['Ratio']).round(ROUNDED_NUM) #Actually As PD not As Stock

            self.mat_on_line.set_index('MATCode', inplace=True, drop=False)

            merged_df.set_index('MATCode', inplace=True, drop=False)

            self.mat_on_line.update(merged_df[['Using', 'ActualRemaining', 'ActualRemainingAsStock']])
            self.mat_on_line.reset_index(inplace = True, drop = True)

            with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
                self.mat_on_line.to_excel(writer, sheet_name=MAT_ON_LINE.SHEET_NAME, startrow=MAT_ON_LINE.SKIPROWS, startcol=0, index=False, header=False)
            unlock_file(file_handle)
            shutil.move(temp_file, file_path)
        except Exception as e:
               if os.path.exists(temp_file):
                   os.remove(temp_file)
               raise Exception('CM3/ update_mat_on_line()/. ', e)
        

    def update_db(self):
        # Update database
        try:

            to_sql_df = self.mats_df[['PlanCode', 'LotNo', 'MATCode', 'LineUnit', 'PlanQty', 'IssuedQty']].copy()
            to_sql_df['Status'] = 'Done'
            with pyodbc.connect(DB_CONNECTION.CONNECTION_STR) as conn:
                cursor = conn.cursor()
                for index, row in to_sql_df.iterrows():
                    query = f"""
                            UPDATE {MATIssueProgress.DB_NAME}
                            SET LineUnit = ?, PlanQty = ?, IssuedQty = ?, Status = ?
                            WHERE PlanCode = ? AND LotNo = ? AND MATCode = ?
                        """
                    cursor.execute(query, (
                        row['LineUnit'],
                        row['PlanQty'],
                        row['IssuedQty'],
                        row['Status'],  # 'Done' already set in DataFrame
                        row['PlanCode'],
                        row['LotNo'],
                        row['MATCode']
                    ))
                conn.commit() 
        except Exception as e:
            raise Exception('Failed to update_db() ', e)

    def log_record(self):

        self.mats_df.rename(columns={'PlanQty': 'MATPlanQty'}, inplace=True)

        columns = [key for key in MAT_ISSUING.DICT.keys()]
        df = self.mats_df[columns]
        
        #Convert to numeric
        columns_to_convert = ['TPRUPlanQty', 'MATPlanQty', 'IssuedQty']
        df[columns_to_convert] = df[columns_to_convert].apply(pd.to_numeric, errors='coerce')

        saving_date = datetime.strptime(self.LotInfo['Date'], "%Y/%m/%d") + M3.IREP_FORM.CONFIG['AdvancedDays']
        this_dir = os.path.join(DIR_DICT.MAT_ISSUING_ROOT, str(saving_date.year), str(saving_date.month))
        this_path = os.path.join(this_dir, 'MAT Issuing.xlsx')

        if not os.path.exists(this_path):
            os.makedirs(this_dir, exist_ok=True)
            shutil.copy(DIR_DICT.MAT_ISSUING_TEMPLATE, this_path)
        try:
            file_path = this_path
            temp_file_name = datetime.now().strftime('%y%m%d%H%M%S%f') + '_M3_log_MAT Issuing.xlsx'
            temp_file = os.path.join(this_dir, temp_file_name)

            original_mtime = os.path.getmtime(file_path)
            shutil.copy2(file_path, temp_file)

            if original_mtime != os.path.getmtime(file_path):
                raise LogException('\nMAT Issuing has just been modified before processing, cannot record data.')
            
            file_handle = lock_file(file_path)
            with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
                df.to_excel(writer, sheet_name=MAT_ISSUING.SHEET_NAME, startrow=writer.sheets[MAT_ISSUING.SHEET_NAME].max_row, startcol=0, index=False, header=False)
            unlock_file(file_handle)
            shutil.move(temp_file, file_path)

        except Exception as e:
            shutil.copy(DIR_DICT.MAT_ISSUING_TEMPLATE, temp_file)
            with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
                df.to_excel(writer, sheet_name=PRODUCTION_RECORD.SHEET_NAME, startrow=writer.sheets[PRODUCTION_RECORD.SHEET_NAME].max_row, startcol=0, index=False, header=False)
            raise LogException('CM3/ log_record()/ Failed to record data.\nPlease check log file: ', temp_file_name, e)