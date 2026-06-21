from defInv import *
import pandas as pd
from CException import *


try:
    formula = pd.read_excel(DIR_DICT.FORMULA, sheet_name=FORMULA.SHEET_NAME, header=None, usecols=FORMULA.USECOLS, skiprows=FORMULA.SKIPROWS, dtype=FORMULA.DTYPE)
    formula.dropna(how='all', inplace = True)
    for index in FORMULA.MAT_INDEX_MATRIX['MATCode']:
        formula[index] = formula[index].astype(str).str.replace(' ', '', regex=True).where(formula[index].notna())

except Exception:
    raise FileAccessException('Failed to read Formula file')

def get_formula(f, PDID):
    df = f
    mats = []

    filter_df = df[df[FORMULA.DICT['PDID']] == PDID]
    # filter_df.fillna(0, inplace = True)

    for i in range(FORMULA.MAX_MAT_NUM):
        if pd.isna(filter_df.iat[0, FORMULA.MAT_INDEX_MATRIX['MATCode'][i]]):
            break
        else:
            mat = ()
            if pd.isna(filter_df.iat[0, FORMULA.MAT_INDEX_MATRIX['Norm'][i]]):
                raise Exception('Formula/ get_formula()/ MATCode: ', filter_df.iat[0, FORMULA.MAT_INDEX_MATRIX['MATCode'][i]], ' Norm is not compatible.')
            for att in FORMULA.MAT_INDEX_MATRIX.keys():
                mat += (filter_df.iat[0, FORMULA.MAT_INDEX_MATRIX[att][i]], )
            mats.append(mat)
    return mats

if __name__ == '__main__':
    print(get_formula(formula, '01190'))