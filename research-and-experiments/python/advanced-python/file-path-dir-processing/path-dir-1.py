import os

PATH = 'C:/A'
DIR = 'X'

global result
result = []

def check_path(path):
    try:
        os.chdir(path)
        return True
    except:
        return False

def get_absolute_path(path):
    root_path = os.getcwd()
    if check_path(path) == True:
        try:
            os.chdir(root_path + '/' + path)
            print('relative')
            return root_path + '/' + path
        except:
            print('absolute')
            return path
    else:
        return None


    
#####################################################################
def check_inside_dir(path, dir):
    if len(os.listdir(path)) > 0:
        for i in os.listdir(path):
            if i == dir:
                result.append(path + '/' + i)
            check_inside_dir(path + '/' + i,  dir)

#####################################################################

# def check_inside_dir(path, dir):
#     try:
#         os.chdir(path)
#         print('We are at: ', path)
#         for i in os.listdir(path):
#             if i == dir:
#                 result.append(path + '/' + i)
#             check_inside_dir(path + '/' + i, dir)
#     except:
#         return

def find(path, dir):
    path = get_absolute_path(path)
    if path != None:
        check_inside_dir(path, dir)
        print(result)
    else:
        print('path invalid')

find(PATH, DIR)