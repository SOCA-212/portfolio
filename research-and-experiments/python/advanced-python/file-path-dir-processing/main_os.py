import os

os.makedirs("my_first_directory/my_second_directory")
print('Where am I? OS: ', os.getcwd())
os.chdir("my_first_directory")
print('Where am I? OS: ', os.getcwd())

os.chdir("my_second_directory")
print('Where am I? OS: ', os.getcwd())

os.chdir("../../my_first_directory")
print('Where am I? OS: ', os.getcwd())

# os.rmdir('my_first_directory')

import os

returned_value = os.system("mkdir my_first_directory")
print(returned_value)
    