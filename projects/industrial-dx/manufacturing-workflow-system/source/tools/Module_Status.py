import pandas as pd
from  defInv import *

def check_lot_status(module, lot_no):
    query = f"SELECT * FROM {LotProgress.DB_LIST[module]} WHERE LotNo = '{lot_no}' and Completion IS NOT NULL"
    df = pd.read_sql(query, con=ENGINE)
    if df.empty:
        return False # False if not completed
    else:
        return True # True if completed