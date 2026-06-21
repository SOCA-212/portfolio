from defInv import *
import pyodbc
import pandas as pd
import json
from CException import *
import shutil
from datetime import datetime
from sqlalchemy import create_engine
from Module_Status import *
from CLot import *
from CPlan import *
import os
import glob
import re
import pyodbc
from Load_Data import LoadData as ld
import math

class CM1(Plan, Lot):

    def __init__(self, plan_code='', data = []):
        try:

            self.PlanCode = plan_code if plan_code else data[-1]
            Plan.__init__(self, PlanCode=self.PlanCode)
            self.data_for_cal = self.qty_master[[key for key in M1.CALCULATE.QTY_MASTER_DICT.keys()]]
            if data:
                self.PlanCode = data[-1]
                self.mat_request_df = None
                self.approved_df = None
                self.metadata = None
                self.mat_request_columns = [key for key in MasterMATRequest.DICT.keys()]
                self.approved_columns = ['MATCode', 'RequestApproved', 'ActualStockOutApproved', 'Status']
                self.get_data(data)
        except Exception as e:
            raise Exception('CM1/ __init__()/ ', e) 

    def refresh_plan_list():
        try:
            pattern = os.path.join(DIR_DICT.PLAN, 'KHSX-??????-??.xlsx')
            matching_files = glob.glob(pattern)
            file_info = []
            query = f"SELECT * FROM {PlanPicking.DB_NAME} WHERE Status = 'Completed'"
            completed_plan_list = pd.read_sql(query, con=ENGINE)['PlanCode'].to_list()
            
            for file in matching_files:
                file_name = os.path.basename(file)
                match = re.search(PLAN.FILE_NAME_STRUCTURE, file_name)
                if match:
                    plan_code = match.group(1)
                    if plan_code not in completed_plan_list:
                        file_info.append((file_name, plan_code))
            
            with pyodbc.connect(DB_CONNECTION.CONNECTION_STR) as conn:
                cursor = conn.cursor()
                cursor.execute('DELETE FROM tblPlanList')
                cursor.commit()
                for file_name, plan_code in file_info:
                    cursor.execute(
                        "INSERT INTO tblPlanList (PlanFileName, PlanCode) VALUES (?, ?)",
                        file_name, plan_code
                    )
                    cursor.commit()
                cursor.close()
        except Exception as e:
            raise Exception('CM1/ refesh_plan_list()/ ', e) 
    def check_confirm(self):
        try:
            query = f"SELECT * from {PlanPicking.DB_NAME} WHERE PlanCode = '{self.PlanCode}'"
            df = pd.read_sql(query, con=ENGINE)
            if df.empty:
                return False
            else:
                return True
        except Exception as e:
            raise Exception('CM1/ check_confirm()/ ', e) 
    def get_data(self, data):
        try:
            temp = []
                
            for i in range(0, len(data) - 1, 6):
                if data[i] == '':
                    break
                else:
                    temp.append((data[i], data[i+1], data[i+2], data[i+3], data[i+4], data[i+5]))
            mat_request_columns = self.mat_request_columns.copy()
            mat_request_columns.remove('PlanCode')
            mat_request_df = pd.DataFrame(data = temp, columns = mat_request_columns)
            mat_request_df['PlanCode'] = self.PlanCode
            self.mat_request_df = mat_request_df[self.mat_request_columns]

            pending_mask = self.mat_request_df['Status'] == 'Pending'
            apply_mask = self.mat_request_df['Status'] == 'Apply'
            done_mask = self.mat_request_df['Status'] == 'Done'
            
            self.mat_request_df_pending = self.mat_request_df[pending_mask].copy()
            self.mat_request_df_apply = self.mat_request_df[apply_mask].copy()
            self.mat_request_df_done = self.mat_request_df[done_mask].copy()

        except Exception as e:
            raise Exception('CM1/ get_data()/ ', e) 
    def get_approved_df(self):
        try:
            mat_request_df = self.mat_request_df.copy()
            mat_request_df['PlanQtyConverted'] = pd.to_numeric(mat_request_df['PlanQtyConverted'], errors='coerce')
            mat_request_df['ActualRemainingConverted'] = pd.to_numeric(mat_request_df['ActualRemainingConverted'], errors='coerce')
            mat_request_df['RequestApproved'] = (mat_request_df['PlanQtyConverted'] - mat_request_df['ActualRemainingConverted']).round(2).clip(lower=0)
            self.approved_df = mat_request_df[self.approved_columns].copy()
        except Exception as e:
            raise Exception('CM1/ get_approved_df()/ ', e) 
    def construct_metadata(self):
        try:
            approved_df = self.approved_df.copy()
            approved_df.dropna(how='all', inplace=True)

            conversion_df = ld.conversion()
            conversion_selected_df = conversion_df[['MATCode', 'LineUnit', 'StockUnit', 'Ratio']]
            self.conversion = conversion_selected_df

            self.original_mtime = os.path.getmtime(DIR_DICT.MAT_ON_LINE)

            mat_on_line_df = ld.mat_on_line()
            self.mat_on_line_df = mat_on_line_df

            try:
                merged_df = pd.merge(mat_on_line_df, approved_df.merge(conversion_selected_df, on='MATCode', how='inner'), on='MATCode', how='right').drop(columns=['StockUnit_y'])
                merged_df.rename(columns={'StockUnit_x': 'StockUnit'}, inplace=True)
            except Exception as e:
                raise M1ApprovedMergeException(e)

            merged_df.drop_duplicates(subset='MATCode', inplace=True)
            self.metadata = merged_df

            return self.metadata
        except Exception as e:
            raise Exception('CM1/ construct_metadata()/ ', e) 
    def process_metadata(self): # This for updating mat_on_line
        try:
            metadata = self.metadata.copy()
            metadata['RequestApproved'] = pd.to_numeric(metadata['RequestApproved'], errors='coerce')  # This will convert strings to numbers and set errors to NaN
            metadata['ActualStockOutApproved'] = pd.to_numeric(metadata['ActualStockOutApproved'], errors='coerce')
            metadata.fillna(0, inplace = True)

            metadata['ActualStockOut'] = metadata['ActualStockOut'] + metadata['ActualStockOutApproved']

            #Need to convert Using from PD to Stock
            # metadata['ActualRemaining'] = metadata['LastRemaining'] + metadata['ActualStockOut'] - metadata['Using']
            metadata['ActualRemaining'] = metadata['LastRemaining'] + metadata['ActualStockOut'] - (metadata['Using']/metadata['Ratio']).round(ROUNDED_NUM)

            metadata['ActualRemaining'] = metadata['ActualRemaining'].clip(lower=0)
            metadata['ActualRemainingAsStock'] = (metadata['ActualRemaining'] * metadata['Ratio']).round(ROUNDED_NUM) #Actually As PD not As Stock

            self.processed_metadata = metadata

            pending_mask = metadata['Status'] == 'Pending'
            applying_mask = metadata['Status'] == 'Apply'

            self.processed_metadata_pending = metadata[pending_mask].copy()
            self.processed_metadata_apply = metadata[applying_mask].copy()

            metadata.loc[applying_mask, 'Status'] = 'Done'
            done_mask = metadata['Status'] == 'Done'

            self.processed_metadata_done = metadata[done_mask].copy()

        except Exception as e:
            raise Exception('CM1/ process_metadata()/ ', e)
        
    # def update_mat_on_line(self): ##BACKUP
    #     try:
    #         with open(DIR_DICT.MAT_ON_LINE, "r+b") as lock_file:
    #             momment = datetime.now().strftime('%y%m%d%H%M%S')
    #             temp_file = momment + '_MAT_ON_LINE.xlsx'
    #             shutil.copy(DIR_DICT.MAT_ON_LINE, temp_file)

    #             self.mat_on_line_df.set_index('MATCode', inplace=True, drop=False)

    #             self.processed_metadata_apply.set_index('MATCode', inplace=True, drop=True)

    #             self.mat_on_line_df.update(self.processed_metadata_apply[['ActualStockOut', 'ActualRemaining', 'ActualRemainingAsStock']])

    #             self.mat_on_line_df.reset_index(inplace = True, drop = True)

    #             with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
    #                 self.mat_on_line_df.to_excel(writer, sheet_name=MAT_ON_LINE.SHEET_NAME, startrow=MAT_ON_LINE.SKIPROWS, startcol=0, index=False, header=False)

    #         shutil.move(temp_file, DIR_DICT.MAT_ON_LINE)
    #     except Exception as e:
    #         raise Exception('CM1/ update_mat_on_line()/ ', e)

    def update_mat_on_line(self):
        try:
            file_path = DIR_DICT.MAT_ON_LINE
            temp_file = datetime.now().strftime('%y%m%d%H%M%S%f') + '_M1_update_MAT_ON_LINE.xlsx'

            shutil.copy2(file_path, temp_file)

            if self.original_mtime != os.path.getmtime(file_path):
                raise Exception('MAT_ON_LINE has just been modified before processing.\nPlease try again.')
            
            file_handle = lock_file(file_path)

            self.mat_on_line_df.set_index('MATCode', inplace=True, drop=False)

            self.processed_metadata_apply.set_index('MATCode', inplace=True, drop=True)

            self.mat_on_line_df.update(self.processed_metadata_apply[['ActualStockOut', 'ActualRemaining', 'ActualRemainingAsStock']])

            self.mat_on_line_df.reset_index(inplace = True, drop = True)

            with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
                self.mat_on_line_df.to_excel(writer, sheet_name=MAT_ON_LINE.SHEET_NAME, startrow=MAT_ON_LINE.SKIPROWS, startcol=0, index=False, header=False)

            unlock_file(file_handle)
            shutil.move(temp_file, file_path)
        except Exception as e:
            if os.path.exists(temp_file):
                os.remove(temp_file)
            raise Exception('CM1/ update_mat_on_line()/ ', e)

    def check_if_any_mat_done(self):
        try:
            metadata = self.metadata.copy()

            applying_metadata = metadata[metadata['Status'] == 'Apply']
            applying_mat_list = applying_metadata['MATCode'].values

            query = f"""SELECT MATCode FROM {MasterMATRequest.TEMP_DB_NAME} 
                    WHERE PlanCode = '{self.PlanCode}' AND Status = 'Done'"""
            completed_mat_list = pd.read_sql(query, con=ENGINE)['MATCode'].values

            for mat in applying_mat_list:
                # if mat in completed_mat_list or mat in completed_mat_list_by_completed_lot:
                if mat in completed_mat_list:
                    raise Exception('MAT ' + mat + ' is already finished. Cannot re-apply.')
        except Exception as e:
            raise Exception('CM1/ check_if_any_mat_done()/ ', e) 
    def log_end(self):
        try:

            applying_completed_mat_list = self.processed_metadata_done['MATCode'].values

            query = f"SELECT LotNo from {MasterLot.DB_NAME} WHERE PlanCode = '{self.PlanCode}'"
            lot_list_df = pd.read_sql(query, con=ENGINE)
            
            lot_list_df['Object'] = lot_list_df['LotNo'].apply(lambda x: CLot.Lot(x))

            for lot in lot_list_df['Object'].values:
                mat_list = [mat[1][0] for mat in lot]
                is_subset = set(mat_list).issubset(applying_completed_mat_list)
                if is_subset == True:
                    lot.log_end('M1')
        except Exception as e:
            raise Exception('CM1/ log_end()/ ', e) 

    def show_MAT_picking(self):
        try:
            mat_on_line_df = ld.mat_on_line()
            mat_on_line_selected = mat_on_line_df[['MATCode', 'ERPMATCode', 'MATName', 'StockUnit']]
            
            query = f"SELECT * FROM tblMasterMATRequestTemp where PlanCode = '{self.PlanCode}'"
            data = pd.read_sql(query, con=ENGINE)
            data['Remark'].fillna('', inplace=True)

            result = []

            data = data.merge(mat_on_line_selected, on='MATCode', how='left')
            columns = [key for key in M1.MAT_REQUEST_PROGRESS.DICT.keys()]
            data = data[columns]

            data['ActualStockOutApproved'].fillna('', inplace=True)
            
            for sheet in range (M1.IREP_FORM.CONFIG['SheetNum']):
                for row in range (M1.IREP_FORM.CONFIG['SheetRow']):
                    for col in [value for value in M1.IREP_FORM.DICT.values() if value not in [M1.IREP_FORM.DICT['RequestApproved'], M1.IREP_FORM.DICT['Difference']]]:
                        if (row + M1.IREP_FORM.CONFIG['SheetRow'] * sheet) < len(data):
                            if col in [value for value in M1.IREP_FORM.DICT.values() if value not in [M1.IREP_FORM.DICT['ActualStockOutApproved'], M1.IREP_FORM.DICT['Remark'], M1.IREP_FORM.DICT['Status']]]:

                                this_cluster = {"item": "","sheet": sheet + 1,"cluster": col + M1.IREP_FORM.CONFIG['ClusterStep'] * row,"type": "string","value" : str(data.iat[row + M1.IREP_FORM.CONFIG['SheetRow'] * sheet, col - M1.IREP_FORM.CONFIG['LeastCol']])}
                                result.append(this_cluster)
                            if col == M1.IREP_FORM.DICT['ActualStockOutApproved']:
                                this_cluster = {"item": "","sheet": sheet + 1,"cluster": col + M1.IREP_FORM.CONFIG['ClusterStep'] * row,"type": "string","value" : str(data.iat[row + M1.IREP_FORM.CONFIG['SheetRow'] * sheet, M1.MAT_REQUEST_PROGRESS.DICT['ActualStockOutApproved']])}
                                result.append(this_cluster)
                            if col == M1.IREP_FORM.DICT['Remark']:
                                this_cluster = {"item": "","sheet": sheet + 1,"cluster": col + M1.IREP_FORM.CONFIG['ClusterStep'] * row,"type": "string","value" : str(data.iat[row + M1.IREP_FORM.CONFIG['SheetRow'] * sheet, M1.MAT_REQUEST_PROGRESS.DICT['Remark']])}
                                result.append(this_cluster)
                            if col == M1.IREP_FORM.DICT['Status']:
                                this_cluster = {"item": "","sheet": sheet + 1,"cluster": col + M1.IREP_FORM.CONFIG['ClusterStep'] * row,"type": "string","value" : str(data.iat[row + M1.IREP_FORM.CONFIG['SheetRow'] * sheet, M1.MAT_REQUEST_PROGRESS.DICT['Status']])}
                                result.append(this_cluster)
                            
                        else:
                            this_cluster = {"item": "","sheet": sheet + 1,"cluster": col + M1.IREP_FORM.CONFIG['ClusterStep'] * row,"type": "string","value" : ''}
                            result.append(this_cluster)
            return result
        except Exception as e:
            raise Exception('CM1/ show_MAT_picking()/ ', e) 
    def check_MAT_under_processing(self):
        try:
            engine = create_engine(DB_CONNECTION.SQLALCHEMY_CONNECTION_STR)
            mat_list_df = self.data_for_cal['MATCode'].copy()
            query = f"SELECT MATCode, PlanCode FROM {MasterMATRequest.TEMP_DB_NAME} WHERE Status != 'Done'"
            under_M1_processing_mat_list_df = pd.read_sql(query, con = engine)
            query = f"SELECT MATCode, PlanCode, LotNo FROM {MATIssueProgress.DB_NAME} WHERE Status IS NULL"
            under_M3_processing_mat_list_df = pd.read_sql(query, con = engine)
            
            with pyodbc.connect(DB_CONNECTION.CONNECTION_STR) as conn:
                cursor = conn.cursor()

                for mat in mat_list_df.values:
                    if mat in under_M1_processing_mat_list_df['MATCode'].values:
                        plan_code_list = under_M1_processing_mat_list_df.loc[under_M1_processing_mat_list_df['MATCode'] == mat, 'PlanCode'].values
                        for plan in plan_code_list:
                            if plan != self.PlanCode:
                                query = f"DELETE FROM {MasterLot.TEMP_DB_NAME} WHERE PlanCode = ?"
                                cursor.execute(query, self.PlanCode)
                                cursor.commit()
                                cursor.close()
                                raise Exception(mat + ' is still under picking in the Plan: ' + plan + '. \n Ready to run M2.')
                            
                    if mat in under_M3_processing_mat_list_df['MATCode'].values:
                        plan_code_list = under_M3_processing_mat_list_df.loc[under_M3_processing_mat_list_df['MATCode'] == mat, 'PlanCode'].values
                        for plan in plan_code_list:
                            if plan != self.PlanCode:
                                lot_no = under_M3_processing_mat_list_df.loc[(under_M3_processing_mat_list_df['MATCode'] == mat) & (under_M3_processing_mat_list_df['PlanCode'] == plan), 'LotNo'].values[0]
                                query = f"DELETE FROM {MasterLot.TEMP_DB_NAME} WHERE PlanCode = ?"
                                cursor.execute(query, self.PlanCode)
                                cursor.commit()
                                cursor.close()
                                raise Exception(mat + ' is still under issuing in the Plan: ' + plan + ' Lot: ' + lot_no + '.\n Ready to run M2.')
        except Exception as e:
            raise Exception('CM1/ check_MAT_under_processing()/ ', e)                
    def provide_data_for_printing(self):
        try:
            with pyodbc.connect(DB_CONNECTION.CONNECTION_STR) as conn:
                query = f"SELECT * FROM {MATByLot.PRINTING_DB_NAME} WHERE PlanCode = '{self.PlanCode}'"
                df = pd.read_sql(query, conn)
                if len(df) > 0:
                    query = f"DELETE FROM {MATByLot.PRINTING_DB_NAME} WHERE PlanCode = '{self.PlanCode}'"
                    cursor = conn.cursor()
                    cursor.execute(query)
                    cursor.commit()
                    cursor.close()

            mat_by_lot = self.qty_by_lot
            mat_by_lot['PlanCode'] = self.PlanCode
            mat_by_lot = mat_by_lot[[key for key in MATByLot.DICT.keys()]]
            engine = create_engine(DB_CONNECTION.SQLALCHEMY_CONNECTION_STR)
            mat_by_lot.to_sql(MATByLot.PRINTING_DB_NAME, con=engine, if_exists='append', index=False, dtype=MATByLot.DTYPE)
        except Exception as e:
            raise Exception('CM1/ provide_data_for_printing()/ ', e)
    def data_by_formula(self):
        try:
            result = []
            for sheet in range (M1.IREP_FORM.CONFIG['SheetNum']):
                for row in range (M1.IREP_FORM.CONFIG['SheetRow']):
                    for col in range(M1.IREP_FORM.CONFIG['LeastCol'], M1.IREP_FORM.CONFIG['MostCol'] + 1):

                        if (row + M1.IREP_FORM.CONFIG['SheetRow'] * sheet) < len(self.data_for_cal):
                            this_cluster = {"item": "","sheet": sheet + 1,"cluster": col + M1.IREP_FORM.CONFIG['ClusterStep'] * row,"type": "string","value" : str(self.data_for_cal.iat[row + M1.IREP_FORM.CONFIG['SheetRow'] * sheet, col - M1.IREP_FORM.CONFIG['LeastCol']])}
                            result.append(this_cluster)
                        else:
                            this_cluster = {"item": "","sheet": sheet + 1,"cluster": col + M1.IREP_FORM.CONFIG['ClusterStep'] * row,"type": "string","value" : ''}
                            result.append(this_cluster)
                    this_cluster = {"item": "","sheet": sheet + 1,"cluster": M1.IREP_FORM.DICT['ActualStockOutApproved'] + M1.IREP_FORM.CONFIG['ClusterStep'] * row,"type": "string","value" : ''}
                    result.append(this_cluster)
                    this_cluster = {"item": "","sheet": sheet + 1,"cluster": M1.IREP_FORM.DICT['Remark'] + M1.IREP_FORM.CONFIG['ClusterStep'] * row,"type": "string","value" : ''}
                    result.append(this_cluster)                
                    this_cluster = {"item": "","sheet": sheet + 1,"cluster": M1.IREP_FORM.DICT['Status'] + M1.IREP_FORM.CONFIG['ClusterStep'] * row,"type": "string","value" : ''}
                    result.append(this_cluster)
            return result
        except Exception as e:
            raise Exception('CM1/ data_by_formula()/ ', e)
    
    def init_M1_data(self):
        
        try:
            with pyodbc.connect(DB_CONNECTION.CONNECTION_STR) as conn:
                cursor = conn.cursor()
                sql_query = f'INSERT INTO {PlanPicking.DB_NAME} (PlanCode, Status, InitialDate) values (? , ?, ?)'
                params = (self.PlanCode, 'Processing', datetime.now())
                cursor.execute(sql_query, params)
                cursor.commit()
                cursor.close()

            self.plan2sql_official()
            
            self.plan['LotNo'].apply(lambda x: Lot(LotNo=x).log_start('M1'))######################
            self.plan['LotNo'].apply(lambda x: Lot(LotNo=x).log_MATIssueProgress())######################

            mat_by_lot = self.qty_by_lot
            mat_by_lot['PlanCode'] = self.PlanCode
            mat_by_lot = mat_by_lot[[key for key in MATByLot.DICT.keys()]]

            engine = create_engine(DB_CONNECTION.SQLALCHEMY_CONNECTION_STR)
            mat_by_lot.to_sql(MATByLot.DB_NAME, con=engine, if_exists='append', index=False, dtype=MATByLot.DTYPE)######################

            to_MasterMATRequest_df = self.data_for_cal[['MATCode', 'PlanQtyConverted', 'ActualRemainingConverted']].copy()
            to_MasterMATRequest_df[['PlanCode', 'ActualStockOutApproved', 'Remark', 'Status']] = [self.PlanCode, None, None, 'Pending']
            columns = [key for key in MasterMATRequest.DICT.keys()]
            to_MasterMATRequest_df = to_MasterMATRequest_df[columns]
            to_MasterMATRequest_df.to_sql(MasterMATRequest.TEMP_DB_NAME, con=engine, if_exists='append', index=False,dtype=MasterMATRequest.DTYPE) ######################

        except Exception as e:
            raise Exception('CM1/ init_M1_data()/ ', e)
        
        
    def plan_picking_status(self): # Get picking status of the plan.
        try:
            query = f"SELECT * FROM {PlanPicking.DB_NAME} WHERE PlanCode = '{self.PlanCode}'"
            df = pd.read_sql(query, con=ENGINE)
            if df.empty:
                self.Plan_Picking_Status = None
                return self.Plan_Picking_Status
            self.Plan_Picking_Status = df.at[0, 'Status']
            # raise Exception(self.Plan_Picking_Status)
            return self.Plan_Picking_Status
        except Exception as e:
            raise Exception('CM1()/ plan_picking_status()/ ', e)
        
    def update_db(self):
        try:
            values = ', '.join(f"('{row.PlanCode}', '{row.MATCode}', '{row.ActualStockOutApproved}', '{row.Remark}', 'Done')" for row in self.mat_request_df_apply.itertuples())
            query = f"""
            UPDATE T
            SET T.ActualStockOutApproved = S.ActualStockOutApproved, T.Remark = S.Remark, T.Status = S.Status
            FROM {MasterMATRequest.TEMP_DB_NAME} T
            JOIN (VALUES {values}) AS S (PlanCode, MATCode, ActualStockOutApproved, Remark, Status)
            ON T.PlanCode = S.PlanCode AND T.MATCode = S.MATCode;
            """

            with pyodbc.connect(DB_CONNECTION.CONNECTION_STR) as conn:
                cursor = conn.cursor()
                cursor.execute(query)
                cursor.commit()
                cursor.close()
        except Exception as e:
            raise Exception('CM1()/ update_db()/ ', e)
        
    def all_done(self): # Check if all the MATs have been picked.
        try:
            query = f"SELECT * FROM {MasterMATRequest.TEMP_DB_NAME} WHERE PlanCode = '{self.PlanCode}' AND Status = 'Pending'"
            df = pd.read_sql(query, con=ENGINE)
            if df.empty:
                return True #All Done
            else:
                return False
        except Exception as e:
            raise Exception('CM1()/ all_done()/ ', e)
        
    def close_plan(self):
        try:
            if self.Plan_Picking_Status == None:
                raise Exception('This PlanCode is not confirmed.')

            elif self.Plan_Picking_Status == 'Completed':
                raise Exception('This PlanCode is already completed!')
            elif self.Plan_Picking_Status == 'Processing':
                if self.all_done():
                    with pyodbc.connect(DB_CONNECTION.CONNECTION_STR) as conn:
                        cursor = conn.cursor()
                        query = f"UPDATE {PlanPicking.DB_NAME} SET Status = 'Completed', CompletedDate = '{datetime.now().strftime('%Y-%m-%d %H:%M:%S')}' WHERE PlanCode = '{self.PlanCode}'"
                        cursor.execute(query)
                        cursor.commit()
                        cursor.close()
                else:
                    raise Exception('M1 is not finished yet. Please check MATs that are not DONE.')
        except Exception as e:
            raise Exception('CM1()/ close_plan()/ ', e)
    
    def log_all_done_record(self):
        #Logging partially using UPDATE####################################################################

        df = self.processed_metadata_apply.copy()

        momment = datetime.now()
        df['Date'] = momment.strftime("%Y/%m/%d %H:%M:%S")

        query = f"SELECT * FROM {MasterMATRequest.TEMP_DB_NAME} WHERE PlanCode = '{self.PlanCode}'"
        db_df = pd.read_sql(query, con=ENGINE)

        db_df.set_index('MATCode', drop=True, inplace=True)

        # df = pd.merge(df, db_df, left_index=True, right_index=True, how='left')

        needed_db_df_columns = [key for key in db_df.columns if key not in df.columns]
        df = df.join(db_df[needed_db_df_columns], how='left')
        
        df.reset_index(inplace=True, drop=False)
        df = df[[key for key in MAT_REQUEST.DICT.keys()]]
        df['Status'] = 'Done'

        ####################################################################
        
        saving_date = momment + M1.IREP_FORM.CONFIG['AdvancedDays']
        this_dir = os.path.join(DIR_DICT.MAT_REQUEST_ROOT, str(saving_date.year), str(saving_date.month))
        this_path = os.path.join(this_dir, 'MAT Request.xlsx')

        if not os.path.exists(this_path):
            os.makedirs(this_dir, exist_ok=True)
            shutil.copy(DIR_DICT.MAT_REQUEST_TEMPLATE, this_path)
        try:

            file_path = this_path
            temp_file_name = datetime.now().strftime('%y%m%d%H%M%S%f') + '_M1_log_MAT Request.xlsx'
            temp_file = os.path.join(this_dir, temp_file_name)

            original_mtime = os.path.getmtime(file_path)
            shutil.copy2(file_path, temp_file)

            if original_mtime != os.path.getmtime(file_path):
                raise LogException('\nMAT Request has just been modified before processing, cannot record data.')
            
            file_handle = lock_file(file_path)
            with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
                df.to_excel(writer, sheet_name=MAT_REQUEST.SHEET_NAME, startrow=writer.sheets[MAT_REQUEST.SHEET_NAME].max_row, startcol=0, index=False, header=False)

            unlock_file(file_handle)
            shutil.move(temp_file, file_path)
        except Exception as e:
            shutil.copy(DIR_DICT.MAT_REQUEST_TEMPLATE, temp_file)
            with pd.ExcelWriter(temp_file, engine='openpyxl', mode='a', if_sheet_exists='overlay') as writer:
                df.to_excel(writer, sheet_name=PRODUCTION_RECORD.SHEET_NAME, startrow=writer.sheets[PRODUCTION_RECORD.SHEET_NAME].max_row, startcol=0, index=False, header=False)
            raise LogException('CM1()/ log_all_done_record()/ Failed to record data.\nPlease check log file: ', temp_file_name, e)
