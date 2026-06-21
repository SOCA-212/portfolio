from defInv import *
import pyodbc
import pandas as pd
from CException import *
import shutil
from datetime import datetime
from Load_Data import LoadData as ld

class CM5:
    def __init__(self, part_no = '', pdid = '', data = []):
        self.PartNo = part_no
        self.PDID = pdid
        self.data1 = {}
        self.data2 = {}
        self.reject_data = pd.DataFrame()
        self.order = None
        self.order_status = None
        self.pre_order_status = None
        self.total_lot = None
        if data:
            self.PartNo = data[M5.IREP_FORM_V2.DICT['PartNo']]
            self.PDID = data[M5.IREP_FORM_V2.DICT['PDID']]
            self.order = int(data[M5.IREP_FORM_V2.CONFIG['OrderIndex']])
            self.order_status = data[M5.IREP_FORM_V2.DICT['Status']]
            self.pre_order_status = data[M5.IREP_FORM_V2.CONFIG['PreOrderStatusIndex']]
            self.total_lot = int(data[M5.IREP_FORM_V2.CONFIG['TotalLotIndex']])

            for key, value in M5.IREP_FORM_V2.DICT.items():
                self.data1[key], self.data2[key] = data[value], data[value + M5.IREP_FORM_V2.CONFIG['ClusterStep']]
            self.get_data()

    def get_data(self):

        query = f"SELECT * FROM {ToStockPending.DB_NAME} WHERE Datetime = '{self.data1['Datetime']}' and TPRUCode = '{self.data1['TPRUCode']}' and PartNo = '{self.data1['PartNo']}' and LotNo = '{self.data1['LotNo']}' and OPID = '{self.data1['OPID']}'"
        df  = pd.read_sql(query, con=ENGINE)
        # df.to_excel(DIR_DICT.TEMP + 'df1.xlsx', index=False)
        for key in ToStockPending.DICT.keys():
            if key not in self.data1.keys():
                self.data1[key] = df.at[0, key]

        query = f"SELECT * FROM {ToStockPending.DB_NAME} WHERE Datetime = '{self.data2['Datetime']}' and TPRUCode = '{self.data2['TPRUCode']}' and PartNo = '{self.data2['PartNo']}' and LotNo = '{self.data2['LotNo']}' and OPID = '{self.data2['OPID']}'"
        df  = pd.read_sql(query, con=ENGINE)
        # df.to_excel(DIR_DICT.TEMP + 'df2.xlsx', index=False)
        for key in ToStockPending.DICT.keys():
            if key not in self.data2.keys():
                self.data2[key] = df.at[0, key]

    def load_to_stock_pending(self):
        query = f"SELECT FORMAT([Datetime], 'yyyy-MM-dd HH:mm:ss') as Datetime, OPID, ERPTPRUCode, PDID, LotNo, TPRUCode, PartNo, ToStock, BoxQty, Customer FROM tblToStockPending where Status IS NULL AND PartNo = '{self.PartNo}' AND PDID = '{self.PDID}' ORDER BY Datetime ASC"
        df  = pd.read_sql(query, con=ENGINE)
        result = []
        for row in range (0, M5.IREP_FORM_V2.CONFIG['MaxRow']):
            for key in M5.IREP_FORM_V2.DICT.keys():
                if (row + 1 <= len(df)) and (key not in ['Location', 'StockStaff', 'Remark', 'Status']):
                    result.append({"item": "", "sheet": 1, "cluster": M5.IREP_FORM_V2.DICT[key] + M5.IREP_FORM_V2.CONFIG['ClusterStep'] * row, "type": "string", "value": str(df.at[row, key])})
                else:
                    result.append({"item": "", "sheet": 1, "cluster": M5.IREP_FORM_V2.DICT[key] + M5.IREP_FORM_V2.CONFIG['ClusterStep'] * row, "type": "string", "value": ''})

        return result
    
    def check_prerequisite(self):
        if self.data1['PartNo'] == '':
            raise Exception('No order to execute.')
        if self.order != 0:
            if self.order_status in ['Đã duyệt', 'Đã hủy']:
                raise Exception('This order is completed.')
            if self.pre_order_status == '':
                raise Exception('Please execute the previous order first.')

        else:
            if self.order_status in ['Đã duyệt', 'Đã hủy']:
                raise Exception('This order is completed.')
            
    def return_approved(self):
        row = self.order * M5.IREP_FORM_V2.CONFIG['CombinedRow']
        result = [{"item": "", "sheet": 1, "cluster": row * M5.IREP_FORM_V2.CONFIG['ClusterStep'] + M5.IREP_FORM_V2.DICT['Status'], "type": "string", "value": 'Đã duyệt'},
                  {"item": "", "sheet": 1, "cluster": (row + 1) * M5.IREP_FORM_V2.CONFIG['ClusterStep'] + M5.IREP_FORM_V2.DICT['Status'], "type": "string", "value": 'Đã duyệt'}]
        return result
    def return_rejected(self):
        result = []
        for row in range(self.order * M5.IREP_FORM_V2.CONFIG['CombinedRow'], self.total_lot * M5.IREP_FORM_V2.CONFIG['CombinedRow']):
            result.append({"item": "", "sheet": 1, "cluster": row * M5.IREP_FORM_V2.CONFIG['ClusterStep'] + M5.IREP_FORM_V2.DICT['Status'], "type": "string", "value": 'Đã hủy'})
        return result
                    

    # def update_TPRU_ON_LINE(self): ##BACKUP

    #     #Clean
    #     try:
    #         with open(DIR_DICT.TPRU_ON_LINE, "r+b") as lock_file:
    #             momment = datetime.now().strftime('%y%m%d%H%M%S')
    #             temp_file = momment + '_TPRU_ON_LINE.xlsx'
    #             shutil.copy(DIR_DICT.TPRU_ON_LINE, temp_file)

    #             tpru_on_line_df = ld.TPRU_on_line()
    #             mask = tpru_on_line_df['PDID'] == self.data1['PDID']
    #             index = tpru_on_line_df.loc[mask].index[0]

    #             NewRemaining = float(self.data1['NewRemaining']) + float(self.data2['NewRemaining'])
    #             tpru_on_line_df.at[index, 'NewRemaining'] = NewRemaining
    #             tpru_on_line_df.at[index, 'NewLotNo'] = '' if NewRemaining == 0 else self.data2['LotNo']

    #             for data in (self.data1, self.data2):
    #                 tpru_on_line_df.at[index, 'OKQty'] += float(data['OKQty'])
    #                 tpru_on_line_df.at[index, 'ToStock'] += float(data['ToStock'])

    #             # try:
    #             with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
    #                 tpru_on_line_df.to_excel(writer, sheet_name=TPRU_ON_LINE.SHEET_NAME, startrow=TPRU_ON_LINE.SKIPROWS, startcol=0, index=False, header=False)
    #             # except Exception as e:
    #             #     raise Exception(e)
    #         shutil.move(temp_file, DIR_DICT.TPRU_ON_LINE)
            
    #     except Exception as e:
    #         raise Exception('CM5/ update_TPRU_on_line()/ ', e)

    def update_TPRU_ON_LINE(self):

        #Clean
        try:
            file_path = DIR_DICT.TPRU_ON_LINE
            temp_file_name = datetime.now().strftime('%y%m%d%H%M%S%f') + '_M5_update_TPRU_ON_LINE.xlsx'
            temp_file = os.path.join(DIR_DICT.HOME, '6. M6-Inventory Final', temp_file_name)

            original_mtime = os.path.getmtime(file_path)
            shutil.copy2(file_path, temp_file)

            tpru_on_line_df = ld.TPRU_on_line()

            if original_mtime != os.path.getmtime(file_path):
                raise Exception('TPRU_ON_LINE has just been modified before processing.\nPlease try again.')
            
            file_handle = lock_file(file_path)

            mask = tpru_on_line_df['PDID'] == self.data1['PDID']
            index = tpru_on_line_df.loc[mask].index[0]

            NewRemaining = float(self.data1['NewRemaining']) + float(self.data2['NewRemaining'])
            tpru_on_line_df.at[index, 'NewRemaining'] = NewRemaining
            tpru_on_line_df.at[index, 'NewLotNo'] = '' if NewRemaining == 0 else self.data2['LotNo']

            for data in (self.data1, self.data2):
                tpru_on_line_df.at[index, 'OKQty'] += float(data['OKQty'])
                tpru_on_line_df.at[index, 'ToStock'] += float(data['ToStock'])

            with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
                tpru_on_line_df.to_excel(writer, sheet_name=TPRU_ON_LINE.SHEET_NAME, startrow=TPRU_ON_LINE.SKIPROWS, startcol=0, index=False, header=False)
            
            unlock_file(file_handle)
            shutil.move(temp_file, file_path)
            
        except Exception as e:
            if os.path.exists(temp_file):
                os.remove(temp_file)
            raise Exception('CM5/ update_TPRU_on_line()/ ', e)
            
    def log(self):

        temp1 = {}
        for key in TO_STOCK.DICT.keys():
            temp1[key] = self.data1[key]

        temp2 = {}
        for key in TO_STOCK.DICT.keys():
            temp2[key] = self.data2[key]

        df = self.reject_data if not self.reject_data.empty else pd.DataFrame(data=[temp1, temp2])

        df['Datetime'] = datetime.now().replace(microsecond=0)

        try:
            df['Datetime'] = df['Datetime'].astype('datetime64[ns]')
        except:
            pass
        df = df.astype({'ToStock': int, 'BoxQty': int})

        date = datetime.strptime(self.data1['Datetime'], '%Y-%m-%d %H:%M:%S').date()
        saving_date = date + M5.IREP_FORM.CONFIG['AdvancedDays']

        this_dir = os.path.join(DIR_DICT.TO_STOCK_ROOT, str(saving_date.year), str(saving_date.month))
        this_path = os.path.join(this_dir, 'To Stock.xlsx')

        if not os.path.exists(this_path):
            os.makedirs(this_dir, exist_ok=True)
            shutil.copy(DIR_DICT.TO_STOCK_TEMPLATE, this_path)
        try:

            file_path = this_path
            temp_file_name = datetime.now().strftime('%y%m%d%H%M%S%f') + '_M5_log_To Stock.xlsx'
            temp_file = os.path.join(this_dir, temp_file_name)

            original_mtime = os.path.getmtime(file_path)
            shutil.copy2(file_path, temp_file)

            if original_mtime != os.path.getmtime(file_path):
                raise LogException('\nTo Stock has just been modified before processing, cannot record data.')
            
            file_handle = lock_file(file_path)

            with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
                df.to_excel(writer, sheet_name=TO_STOCK.SHEET_NAME, startrow=writer.sheets[TO_STOCK.SHEET_NAME].max_row, startcol=0, index=False, header=False)
            
            unlock_file(file_handle)
            shutil.move(temp_file, file_path)
        except Exception as e:
            shutil.copy(DIR_DICT.TO_STOCK_TEMPLATE, temp_file)
            with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
                df.to_excel(writer, sheet_name=PRODUCTION_RECORD.SHEET_NAME, startrow=writer.sheets[PRODUCTION_RECORD.SHEET_NAME].max_row, startcol=0, index=False, header=False)
            raise LogException( 'CM5/ log()/ Failed to record data.\nPlease check log file: ', temp_file_name, e)

    def approve(self):

        # update TPRU_ON_LINE
        self.update_TPRU_ON_LINE()

        with pyodbc.connect(DB_CONNECTION.CONNECTION_STR) as conn:
            cursor = conn.cursor()

            for data in [self.data1, self.data2]:

                query = f"""UPDATE {ToStockPending.DB_NAME} SET  Location = '{data['Location']}', Status = 'Approved', Remark = '{data['Remark']}', StockStaff = '{data['StockStaff']}' 
                WHERE Datetime = '{data['Datetime']}' and PDID = '{data['PDID']}' and PartNo = '{data['PartNo']}' and LotNo = '{data['LotNo']}' and OPID = '{data['OPID']}'"""
                cursor.execute(query)
                cursor.commit()

            cursor.close()

        self.data1['Status'], self.data2["Status"] = 'Approved', 'Approved'
        try:
            self.log()
        except Exception as e:
            raise LogException(e)

    def reject(self):
        query = f"select * from {ToStockPending.DB_NAME} where PartNo = '{self.PartNo}' and PDID = '{self.PDID}' and Status IS NULL"
        self.reject_data = pd.read_sql(query, con=ENGINE)

        with pyodbc.connect(DB_CONNECTION.CONNECTION_STR) as conn:

            cursor = conn.cursor()

            query = f"UPDATE {ToStockPending.DB_NAME} SET Location = '{self.data1['Location']}', StockStaff = '{self.data1['StockStaff']}', Remark = '{self.data1['Remark']}', Status = 'Rejected' WHERE PartNo = '{self.data1['PartNo']}' and PDID = '{self.PDID}' and Status IS NULL"
            cursor.execute(query)
            cursor.commit()
            cursor.close()

        self.reject_data[['Location', 'StockStaff', 'Remark', 'Status']] = [self.data1['Location'], self.data1['StockStaff'], self.data1['Remark'], 'Rejected'] 
        # self.reject_data.to_excel(DIR_DICT.TEMP+'reject_data.xlsx',index=False)

        try:
            self.log()
        except Exception as e:
            raise LogException(e)