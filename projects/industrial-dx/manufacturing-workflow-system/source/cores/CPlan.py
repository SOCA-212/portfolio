import qr
from defInv import *
import CLot
import pandas as pd
from CException import *
import json
import pyodbc
from sqlalchemy import create_engine
from Load_Data import LoadData as ld

class Plan():

    def __init__(self, PlanCode):
        self.PlanCode = PlanCode
        self.file_name = 'KHSX-' + PlanCode + '.xlsx'
        self.plan_path = DIR_DICT.PLAN + self.file_name
        self.plan = pd.DataFrame()

        self.qty_by_lot = pd.DataFrame()
        self.qty_by_mat = pd.DataFrame()
        self.qty_master = pd.DataFrame()

        self.get_plan()
        self.plan2sql_temp()
        self.get_qty()
        self.construct_qty_master()

    def get_plan(self):
        try:
            plan_db_columns = [key for key in MasterLot.DICT.keys()]

            plan_df = ld.plan(self.plan_path)
            filtered_plan_df = plan_df[(plan_df['Step'] == 'Final') & (~plan_df['PDID'].isna()) & (~plan_df['LotNo'].isna())]

            tpru_list = filtered_plan_df['TPRUCode'].values
            tpru_on_line_list = ld.TPRU_on_line()['TPRUCode'].values
            for tpru in tpru_list:
                if tpru not in tpru_on_line_list:
                    raise Exception('CPlan/ get_plan()/ Missing TPRUCode: ', tpru, ' in TPRU_on_line.')
                
            filtered_plan_df['LotQR'] = filtered_plan_df['LotNo'].apply(qr.encode)
            filtered_plan_df['PlanCode'] = self.PlanCode

            filtered_plan_df = filtered_plan_df[plan_db_columns]
            filtered_plan_df.fillna('', inplace = True)
            self.plan = filtered_plan_df
            
        except Exception as e:
            raise Exception('CPlan/ get_plan()/ ', e)
    
    def plan2sql_temp(self):
        try:
            this_plan = self.plan.copy()
            # this_plan.to_excel(DIR_DICT.TEMP+'plan2sqlTEMP.xlsx', index=False)

            columns = ', '.join(this_plan.columns)
            placeholders = ', '.join(['?'] * len(this_plan.columns))

            conn = pyodbc.connect(DB_CONNECTION.CONNECTION_STR)
            cursor = conn.cursor()

            sql_query = f'''
            SELECT * from {MasterLot.TEMP_DB_NAME} WHERE PlanCode = ?
            '''
            cursor.execute(sql_query, self.PlanCode)
            data = cursor.fetchall()
            conn.commit()

            if len(data) > 0:
                sql_query = f'''
                DELETE from {MasterLot.TEMP_DB_NAME} WHERE PlanCode = ?
                '''
                cursor.execute(sql_query, self.PlanCode)
                conn.commit()

            sql_query = f'''
            INSERT INTO {MasterLot.TEMP_DB_NAME} ({columns}) values ({placeholders})
            '''
            cursor.executemany(sql_query, this_plan.values.tolist())
            conn.commit()

            cursor.close()
            conn.close()
     
        except Exception as e:
            raise Exception('CPlan/ plan2sql_temp()/ ', e)
        
    def plan2sql_printing(self):
        try:    
            this_plan = self.plan.copy()
            # this_plan.to_excel(DIR_DICT.TEMP+'plan2sqlTEMP.xlsx', index=False)

            table = MasterLot.PRINTING_DB_NAME

            columns = ', '.join(this_plan.columns)
            placeholders = ', '.join(['?'] * len(this_plan.columns))

            conn = pyodbc.connect(DB_CONNECTION.CONNECTION_STR)
            cursor = conn.cursor()

            sql_query = f'''
            SELECT * from {table} WHERE PlanCode = ?
            '''
            cursor.execute(sql_query, self.PlanCode)
            data = cursor.fetchall()
            conn.commit()

            if len(data) > 0:
                sql_query = f'''
                DELETE from {table} WHERE PlanCode = ?
                '''
                cursor.execute(sql_query, self.PlanCode)
                conn.commit()

            sql_query = f'''
            INSERT INTO {table} ({columns}) values ({placeholders})
            '''
            cursor.executemany(sql_query, this_plan.values.tolist())
            conn.commit()

            cursor.close()
            conn.close()
     
        except Exception as e:
            raise Exception('CPlan/ plan2sql_printing()/ ', e)
        
    def plan2sql_official(self):
        try:
            this_plan = self.plan.copy()

            engine = create_engine(DB_CONNECTION.SQLALCHEMY_CONNECTION_STR)
            this_plan.to_sql(MasterLot.DB_NAME, con=engine, if_exists='append', index=False, dtype=MasterLot.DTYPE)
            engine.dispose()

            conn = pyodbc.connect(DB_CONNECTION.CONNECTION_STR)
            cursor = conn.cursor()
            query = f"DELETE FROM {MasterLot.TEMP_DB_NAME} WHERE PlanCode = ?"
            cursor.execute(query, self.PlanCode)
            cursor.commit()
            cursor.close()
            conn.close()
        except Exception as e:
            raise Exception('CPlan/ plan2sql_official()/ ', e)
        
    def get_qty(self):
        try:
            this_plan = self.plan.copy()
            # this_plan[['mats', 'vector']] = pd.DataFrame.from_records([(instance.mat_list, instance.vector) for instance in this_plan['LotNo'].apply(CLot.Lot)], index=this_plan.index)
            this_plan['mats'], this_plan['vector'] = zip(*[(instance.mat_list, instance.vector) for instance in this_plan['LotNo'].apply(CLot.Lot)])

            new_df = this_plan[['LotNo', 'mats', 'vector']].copy()
            exploded_df = new_df.explode(['mats', 'vector'], ignore_index=True)

            exploded_df[[key for key in MAT_ATT_DICT.keys()]] = pd.DataFrame(exploded_df['mats'].tolist(), index=exploded_df.index)

            df = exploded_df[['LotNo', 'MATCode', 'ERPMATCode', 'MATName', 'LineUnit', 'vector']].copy()
            df.rename(columns={'vector': 'PlanQty'}, inplace=True)
            # df.to_excel(DIR_DICT.TEMP + 'exploded.xlsx', index=False)

            df['PlanQty'] = df['PlanQty'].apply(lambda x: round(x, ROUNDED_NUM))

            self.qty_by_lot = df

            grouped_df =  df.groupby('MATCode').agg({
                                                        'ERPMATCode': 'first',
                                                        'MATName': 'first',
                                                        'LineUnit': 'first',
                                                        'PlanQty': 'sum'
                                                        }).reset_index()
            self.qty_by_mat = grouped_df
            # self.qty_by_mat.to_excel(DIR_DICT.TEMP+'qty_by_mat.xlsx', index=False)
        except Exception as e:
            raise Exception('CPlan/ get_qty()/ ', e)

    def construct_qty_master(self):
        try:
            qty_by_mat = self.qty_by_mat
            mats_list = qty_by_mat['MATCode'].values

            # Merge with mat on line and conversion

            mat_on_line_df = ld.mat_on_line()
            mat_on_line_selected = mat_on_line_df[['MATCode', 'ActualRemaining']]
            mat_on_line_selected.fillna(MAT_ON_LINE.DEFAULT_VALUES['ActualRemaining'], inplace = True)
            for mat in mats_list:
                if mat not in mat_on_line_df['MATCode'].values:
                    raise Exception('CPlan/ contruct_qty_master()/ Missing MATCode: ', mat, ' in MAT_on_line.')

            conversion_df = ld.conversion()
            conversion_selected = conversion_df[['MATCode', 'StockUnit', 'Ratio']]
            conversion_selected.fillna(CONVERSION.DEFAULT_VALUES['Ratio'], inplace = True)
            for mat in mats_list:
                if mat not in conversion_df['MATCode'].values:
                    raise Exception('CPlan/ contruct_qty_master()/ Missing MATCode: ', mat, ' in Conversion.')
                            
            merged_df = qty_by_mat.merge(mat_on_line_selected, on='MATCode', how='left').merge(conversion_selected, on='MATCode', how='left')
            merged_df.fillna(0, inplace= True)
            
            merged_df['PlanQtyConverted'] = merged_df['PlanQty']/merged_df['Ratio']
            merged_df['PlanQtyConverted'] = merged_df['PlanQtyConverted'].apply(lambda x: round(x, ROUNDED_NUM))

            #No need to convert ActualRemaining
            # merged_df['ActualRemainingConverted'] = merged_df['ActualRemaining']/merged_df['Ratio']
            # merged_df['ActualRemainingConverted'] = merged_df['ActualRemainingConverted'].apply(lambda x: round(x, ROUNDED_NUM))
            merged_df['ActualRemainingConverted'] = merged_df['ActualRemaining']

            qty_master_columns = ['MATCode', 'ERPMATCode', 'MATName', 'LineUnit', 'StockUnit', 'PlanQty', 'PlanQtyConverted', 'ActualRemaining', 'ActualRemainingConverted', 'Ratio']

            self.qty_master = merged_df[qty_master_columns]

        except Exception as e:
            raise Exception('CPlan/ construct_qty_master()/ ', e)

if __name__ == '__main__':
    this_plan = Plan('250109-03')
    this_plan.plan2sql_official()
    print(this_plan.qty_by_mat)