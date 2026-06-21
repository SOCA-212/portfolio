from defInv import *
import pyodbc
from CException import *
import formula
from formula import formula as f
from datetime import datetime
import pandas as pd
from sqlalchemy import create_engine

class Lot():
    def __init__(self, LotNo = ''):
        self.LotNo = LotNo

        try:
            conn = pyodbc.connect(DB_CONNECTION.CONNECTION_STR)
            sql_query = f'''
            SELECT * from {MasterLot.DB_NAME} WHERE LotNo = ?
            '''
            cursor = conn.cursor()
            cursor.execute(sql_query, self.LotNo)
            data = cursor.fetchall()[0]
            cursor.commit()
            cursor.close()
            conn.close()

            self.LotQR, self.PlanCode, self.TPRUCode, self.ERPTPRUCode, self.PDID, \
            self.PartNo, self.Customer, self.Machine, self.Step, self.PlanQty = data[MasterLot.DICT['LotQR']:len(MasterLot.DICT)]
            
        except Exception:
            try:
                conn = pyodbc.connect(DB_CONNECTION.CONNECTION_STR)

                sql_query = f'''
                SELECT * from {MasterLot.TEMP_DB_NAME} WHERE LotNo = ?
                '''
                cursor = conn.cursor()
                cursor.execute(sql_query, self.LotNo)
                data = cursor.fetchall()[0]
                cursor.commit()
                cursor.close()
                conn.close()

                self.LotQR, self.PlanCode, self.TPRUCode, self.ERPTPRUCode, self.PDID, \
                self.PartNo, self.Customer, self.Machine, self.Step, self.PlanQty = data[MasterLot.DICT['LotQR']:len(MasterLot.DICT)]

            except Exception as e:
                raise Exception('CLot/ _init_()/ Failed to get LotNo: ', self.LotNo, '\nPlease confirm M1 executed! ', e)    
        
        self.mat_list = []
        self.mat_index = 0
        self.vector = []
        self.vector_converted = []

        self.get_mats()
        self.get_vector()

    def get_mats(self):
        try:
            self.mat_list = formula.get_formula(f, self.PDID)
        except Exception as e:
            raise Exception('CLot/ get_mats()/ Missing PDID: ', self.PDID, ' in Masterdata1. ', e)
    
    def get_vector(self):
        try:
            for i in self.mat_list:
                self.vector.append(round(self.PlanQty / float(i[FORMULA.DICT['Norm']]), ROUNDED_NUM))
        except Exception as e:
            raise Exception('CLot/ get_mats()/ Failed to calculate PDID: ', self.PDID, ' in Masterdata1. ', e)
    
    def __iter__(self):
        return self
    
    def __next__(self):
        if self.mat_index == len(self.mat_list):
            raise StopIteration
        else:
            self.mat_index += 1
            return [self.vector[self.mat_index - 1], self.mat_list[self.mat_index - 1]]
        
    def log_start(self, process):
        try:
            lot_no = self.LotNo
            plan_code = self.PlanCode
            table_name = LotProgress.DB_LIST[process]
            conn = pyodbc.connect(DB_CONNECTION.CONNECTION_STR)
            cursor = conn.cursor()
            query = f'SELECT * FROM {table_name} WHERE LotNo = ?'
            data = cursor.execute(query, lot_no).fetchall()
            cursor.commit()

            if len(data) == 0:
                columns = ', '.join([key for key in LotProgress.DICT.keys() if key != 'Completion'])
                placeholders = ', '.join(['?'] * (len(LotProgress.DICT.keys()) - 1))
                query = f'INSERT INTO {table_name} ({columns}) values ({placeholders})'
                para = (lot_no, plan_code, datetime.now())
                cursor.execute(query, para)
                cursor.commit()
                cursor.close()
                conn.close()
                return True
            elif len(data) == 1:
                cursor.close()
                conn.close()
                return False
        except Exception as e:
            raise Exception('CLot/ log_start()/ ', e)
        
    def log_end(self, process):
        try:
            lot_no = self.LotNo
            table_name = LotProgress.DB_LIST[process]
            conn = pyodbc.connect(DB_CONNECTION.CONNECTION_STR)
            cursor = conn.cursor()
            query = f'SELECT * FROM {table_name} WHERE LotNo = ?'
            data = cursor.execute(query, lot_no).fetchall()
            cursor.commit()

            if len(data) == 1:
                completion = data[0][LotProgress.DICT['Completion']]
                if completion is None:
                    query = f'UPDATE {table_name} SET Completion = ? WHERE LotNo = ?'
                    para = (datetime.now(), lot_no)
                    cursor.execute(query, para)
                    cursor.commit()
                    cursor.close()
                    conn.close()
                    return True
                else:
                    cursor.close()
                    conn.close()
                    return False
            elif len(data) ==0:
                cursor.close()
                conn.close()
                raise Exception(process + lot_no + ' this Lot is not logged as started yet.')
        except Exception as e:
            raise Exception('CLot/ log_end()/ ', e)
        
    def log_MATIssueProgress(self):
        ################################################################### Problem ###############################################################################
        try:
            mat_code_list = {'MATCode': [mat[0] for mat in self.mat_list]}
            mat_code_list_df = pd.DataFrame(data=mat_code_list)
            mat_code_list_df[['PlanCode', 'LotNo', 'PlanQty', 'IssuedQty', 'Status']] = [self.PlanCode, self.LotNo, None, None, None]

            # mat_code_list_df.to_excel(DIR_DICT.TEMP+'mat_code_list_df.xlsx', index=False)
            
            mat_code_list_df.to_sql(MATIssueProgress.DB_NAME, con=ENGINE, if_exists='append', index=False, dtype=MATIssueProgress.DTYPE)
        except Exception as e:
            raise Exception('CLot/ log_MATIssueProgress/ ', e)
        
if __name__ == '__main__':
    try:
        this_lot = Lot('250102-035')
        # this_lot.log_start('M1')
        # this_lot.log_end('M1')
        for mat in this_lot:
            print(mat)
    except Exception as e:
        print(e)