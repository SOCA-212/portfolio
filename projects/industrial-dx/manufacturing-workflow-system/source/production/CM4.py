from defInv import *
import pyodbc
import pandas as pd
import json
from CException import *
import shutil
from datetime import datetime, timedelta
from sqlalchemy import create_engine
from Load_Data import LoadData as ld
import time


class CM4:
    def __init__(self, lot_no = '', tpru_code = '', pdid = '', data = []):
        self.LotNo = lot_no
        self.TPRUCode = tpru_code
        self.PDID = pdid
        self.data = {}

        if data:
            self.get_data(data)

    
    def get_data(self, data):

        try:
            for key, value in M4.IREP_FORM.DICT.items():
                self.data[key] = data[value]

            self.data['Datetime'] = datetime.now().replace(microsecond=0)
        except Exception as e:
            raise Exception("CM4/ get_data()", e)

    def check_form_status(self, form_status = ''):
        if form_status in ['COMPLETED', 'LOG', 'PASS', 'TPRU_ON_LINE', 'TO_STOCK']:
            raise Exception('This Form is already completed.\nPlease create a new one.')

    def load_lot(self):
        result = []

        with pyodbc.connect(DB_CONNECTION.CONNECTION_STR) as conn:
            query = f"SELECT * from {MasterLot.DB_NAME} WHERE LotNo = '{self.LotNo}'"

            lot_df = pd.read_sql(query, conn)

            if lot_df.empty:
                raise Exception('This LotNo is invalid.')

            lot_columns = [key for key in MasterLot.DICT.keys() if key not in ['LotQR', 'Machine', 'Step']]
            lot_df = lot_df[lot_columns]

            for key in (k for k in M4.IREP_FORM.LOT_DICT.keys() if k not in ['Date', 'OPID']):
                result.append({"item": "","sheet":  1,"cluster": M4.IREP_FORM.LOT_DICT[key],"type": "string","value" : str(lot_df.at[0, key])})

            return result

    def last_remaining_TPRU_ON_LINE(self):
        tpru_on_line_df = ld.TPRU_on_line()
        this_tpru_data = tpru_on_line_df.loc[tpru_on_line_df['PDID'] == self.PDID].copy()
        this_tpru_data.reset_index(level=None, drop=True, inplace=True, col_level=0, col_fill="")

        if not this_tpru_data.empty:
            last_remaining = this_tpru_data.at[0, 'NewRemaining']
            last_lot_no = this_tpru_data.at[0, 'NewLotNo']
            return {"LastRemaining": last_remaining, "LastLotNo": last_lot_no}
        else:
            raise Exception('TPRU missing in TPRU_ON_LINE')
    def last_remaining_stock_pending(self):

        query = f"SELECT * FROM {ToStockPending.DB_NAME} WHERE PDID = '{self.PDID}' AND Status IS NULL ORDER BY Datetime DESC"
        df = pd.read_sql(query, ENGINE)
        # print(rc.empty)
        if not df.empty:
            last_remaining,  last_lot_no= df.at[0, 'NewRemaining'] + df.at[1, 'NewRemaining'], df.at[0, 'LotNo']
        else:
            temp = self.last_remaining_TPRU_ON_LINE()
            last_remaining, last_lot_no = temp['LastRemaining'], temp['LastLotNo']
    
        return {"LastRemaining": last_remaining, "LastLotNo": last_lot_no}
  
    def to_stock(self):
        temp = {}
        for key in ToStockPending.DICT.keys():
            temp[key] = self.data[key] if key in self.data.keys() else None

        df = pd.DataFrame(data=[temp])

        df1 = df.copy()
        df2 = df.copy()

        df2.at[0, 'Datetime'] = df1.at[0, 'Datetime'] + timedelta(seconds=1)

        df1.at[0, 'LotNo'] = self.data['LastLotNo']
        df1.at[0, 'OKQty'] = 0
        
        A, B, C, D = float(self.data['OKQty']), float(self.data['LastRemaining']), float(self.data['ToStock']), float(self.data['NewRemaining'])

        if D == 0:
            df1.at[0, 'ToStock'], df2.at[0, 'ToStock'] = B, A
            df1.at[0, 'NewRemaining'], df2.at[0, 'NewRemaining'] = 0, 0

            # df1.at[0, 'LotNo'], df2.at[0, 'LotNo'] = '', ''
        
        elif D > 0 and C <= B:
            df1.at[0, 'ToStock'], df2.at[0, 'ToStock'] = C, 0
            df1.at[0, 'NewRemaining'], df2.at[0, 'NewRemaining'] = B - C, A
        
        elif D > 0 and C > B:
            df1.at[0, 'ToStock'], df2.at[0, 'ToStock'] = B, C - B
            df1.at[0, 'NewRemaining'], df2.at[0, 'NewRemaining'] = 0, D
        else:
            raise Exception("CM4/ to_stock()/ Cannot process this data! Check 'OKQty', 'LastRemaining', 'ToStock', 'NewRemaining'")

        query = f"SELECT * FROM {ToStockPending.DB_NAME} WHERE Datetime = '{self.data['Datetime']}' and PartNo = '{self.data['PartNo']}'"
        if not pd.read_sql(query, con=ENGINE).empty:
            raise Exception('Record existed!!!')
        df1.to_sql(ToStockPending.DB_NAME, con=ENGINE, if_exists='append', index=False, dtype=ToStockPending.DTYPE)
        df2.to_sql(ToStockPending.DB_NAME, con=ENGINE, if_exists='append', index=False, dtype=ToStockPending.DTYPE)
        
    
    # def update_TPRU_on_line(self): ##BACKUP

    #     try:

    #         with open(DIR_DICT.TPRU_ON_LINE, "r+b") as lock_file:
    #             momment = datetime.now().strftime('%y%m%d%H%M%S')
    #             temp_file = momment + '_TPRU_ON_LINE.xlsx'
    #             shutil.copy(DIR_DICT.TPRU_ON_LINE, temp_file)

    #             # temp = {}
    #             # for key in ToStockPending.DICT.keys():
    #             #     temp[key] = self.data[key] if key in self.data.keys() else None
    #             # data = temp

    #             tpru_on_line_df = ld.TPRU_on_line()
    #             mask = tpru_on_line_df['PDID'] == self.data['PDID']
    #             index = tpru_on_line_df.loc[mask].index[0]

    #             # Update the DataFrame directly
    #             tpru_on_line_df.at[index, 'NewRemaining'] = float(self.data['NewRemaining'])
    #             tpru_on_line_df.at[index, 'NewLotNo'] = '' if float(self.data['NewRemaining']) == 0 else self.data['LotNo']
    #             tpru_on_line_df.at[index, 'OKQty'] += float(self.data['OKQty'])
    #             tpru_on_line_df.at[index, 'ToStock'] += float(self.data['ToStock'])

    #             with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
    #                 tpru_on_line_df.to_excel(writer, sheet_name=TPRU_ON_LINE.SHEET_NAME, startrow=TPRU_ON_LINE.SKIPROWS, startcol=0, index=False, header=False)
    #         shutil.move(temp_file, DIR_DICT.TPRU_ON_LINE)

    #     except Exception as e:
    #         raise Exception('CM4/ update_TPRU_on_line()/ ', e)

    def update_TPRU_on_line(self):

        try:
            file_path = DIR_DICT.TPRU_ON_LINE
            temp_file = datetime.now().strftime('%y%m%d%H%M%S%f') + '_M4_update_TPRU_ON_LINE.xlsx'

            original_mtime = os.path.getmtime(file_path)
            shutil.copy2(file_path, temp_file)

            tpru_on_line_df = ld.TPRU_on_line()

            if original_mtime != os.path.getmtime(file_path):
                raise Exception('TPRU_ON_LINE has just been modified before processing.\nPlease reload Last Remaining and try again.')
            
            file_handle = lock_file(file_path)

            mask = tpru_on_line_df['PDID'] == self.data['PDID']
            index = tpru_on_line_df.loc[mask].index[0]

            # Update the DataFrame directly
            tpru_on_line_df.at[index, 'NewRemaining'] = float(self.data['NewRemaining'])
            tpru_on_line_df.at[index, 'NewLotNo'] = '' if float(self.data['NewRemaining']) == 0 else self.data['LotNo']
            tpru_on_line_df.at[index, 'OKQty'] += float(self.data['OKQty'])
            tpru_on_line_df.at[index, 'ToStock'] += float(self.data['ToStock'])

            with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
                tpru_on_line_df.to_excel(writer, sheet_name=TPRU_ON_LINE.SHEET_NAME, startrow=TPRU_ON_LINE.SKIPROWS, startcol=0, index=False, header=False)
            
            unlock_file(file_handle)
            shutil.move(temp_file, file_path)

        except Exception as e:
            if os.path.exists(temp_file):
                os.remove(temp_file)
            raise Exception('CM4/ update_TPRU_on_line()/ ', e)
    
    def record(self):
        temp = {}
        for key in PRODUCTION_RECORD.DICT.keys():
            temp[key] = self.data[key]
        df = pd.DataFrame(data=[temp])

        #Convert to numeric
        columns_to_convert = ['OKQty', 'NGQty', 'D1Qty', 'D2Qty', 'D3Qty', 'D4Qty', 'LastRemaining', 'ToStock', 'NewRemaining']
        df[columns_to_convert] = df[columns_to_convert].apply(pd.to_numeric, errors='coerce')

        df['Start'] = df['Date'] + ' ' + df['Start']
        df['Start'] = df['Start'].astype('datetime64[ns]')
    
        momment = datetime.now().replace(microsecond=0)
        df['End'] = momment
        df['End'] = df['End'].astype('datetime64[ns]')
        
        saving_date = momment.date() + M4.IREP_FORM.CONFIG['AdvancedDays']

        this_dir = os.path.join(DIR_DICT.PRODUCTION_ROOT, str(saving_date.year), str(saving_date.month))
        this_path = os.path.join(this_dir, 'Production Record.xlsx')

        if not os.path.exists(this_path):
            os.makedirs(this_dir, exist_ok=True)
            shutil.copy(DIR_DICT.PRODUCTION_RECORD_TEMPLATE, this_path)

        max_retries = 5
        retry_delay = 1
        attempt = 0
        file_handle = None

        while attempt < max_retries:
            try:
                file_path = this_path
                moment = datetime.now().strftime('%y%m%d%H%M%S%f')         

                temp_file_name = moment + '_M4_log_Production Record.xlsx'
                temp_file = os.path.join(this_dir, temp_file_name)

                backup_file_name = moment + '_M4_Production Record [BACKUP].xlsx'
                backup_file = os.path.join(this_dir, backup_file_name)

                original_mtime = os.path.getmtime(file_path)

                shutil.copy2(file_path, backup_file) #--> BACKUP handling
                shutil.copy2(file_path, temp_file) #--> TEMP handling

                if original_mtime != os.path.getmtime(file_path):
                    raise LogException('\nProduction Record has just been modified before processing, cannot record data.')
                
                file_handle = lock_file(file_path) #--> FILE handling

                with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
                    df.to_excel(writer, sheet_name=PRODUCTION_RECORD.SHEET_NAME, startrow=writer.sheets[PRODUCTION_RECORD.SHEET_NAME].max_row, startcol=0, index=False, header=False)
                
                unlock_file(file_handle) #--> FILE handling
                shutil.move(temp_file, file_path) #--> TEMP | FILE
                if os.path.exists(file_path) and os.path.getsize(file_path) != 0:
                    os.remove(backup_file) #--> BACKUP handling
                break

            except Exception as e:
                attempt += 1
                time.sleep(retry_delay)

                if attempt < max_retries:
                    if os.path.exists(temp_file):
                        os.remove(temp_file)
                    if os.path.exists(backup_file):
                        os.remove(backup_file)

                elif attempt == max_retries:

                    if os.path.exists(temp_file):
                        os.remove(temp_file)

                    shutil.copy(DIR_DICT.PRODUCTION_RECORD_TEMPLATE, temp_file)
                    with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
                        df.to_excel(writer, sheet_name=PRODUCTION_RECORD.SHEET_NAME, startrow=writer.sheets[PRODUCTION_RECORD.SHEET_NAME].max_row, startcol=0, index=False, header=False)
                    
                    if file_handle:
                        unlock_file(file_handle) #--> FILE handling

                    ########################## check if file_path broken
                    if not os.path.exists(file_path) or os.path.getsize(file_path) == 0:
                        shutil.copy2(backup_file, file_path)
                        if os.path.exists(file_path) and os.path.getsize(file_path) != 0:
                            os.remove(backup_file) #--> BACKUP handling
                    else:
                        pass
                    raise LogException(' Successful! \nCM4/ record()/ Failed to record data.\n Please check log file: ', temp_file_name, e)
            
if __name__ == '__main__':
    m4 = CM4('241125-013')