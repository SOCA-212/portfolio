import os

PATH = 'C:/A'
DIR = 'X'

# class DirectorySearcher:
#     def find(self, path, dir):
#         try:
#             os.chdir(path)
#             print('|    -', end='')
#         except OSError:
#             # Doesn't process a file that isn't a directory.
#             return

#         current_dir = os.getcwd()
#         print('current dir: ', current_dir)
#         print(os.listdir(current_dir))
#         for entry in os.listdir(current_dir):
#             print('current dir: ', current_dir)
#             print('entry: ', entry)
#             print('|    -', end='')
#             if entry == dir:
#                 print('|    -|', end='')
#                 print('found: ', current_dir + "\\" + dir)
#             self.find(current_dir + "\\" + entry, dir)

# directory_searchv3er = DirectorySearcher()
# directory_searchv3er.find(PATH, DIR)

class DirectorySearcher:
    def find(self, path, dir):
        try:
            os.chdir(path)
        except OSError:
            # Doesn't process a file that isn't a directory.
            return

        current_dir = os.getcwd()
        for entry in os.listdir(current_dir):
            if entry == dir:
                print(current_dir + "\\" + dir)
            self.find(current_dir + "\\" + entry, dir)

directory_searchv3er = DirectorySearcher()
directory_searchv3er.find(PATH, DIR)
    