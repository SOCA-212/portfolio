from os import strerror

path = 'C:\\Users\\V2122\\OneDrive - KDDI Viet Nam\\Desktop\\Project\\PCAP\M4\\LAB01input.txt'
dest = 'C:\\Users\\V2122\\OneDrive - KDDI Viet Nam\\Desktop\\Project\\PCAP\M4\\LAB01input.txt.hist'

stream = open(path, 'rt')

buffer = stream.read()
buffer = buffer.replace(' ', '')
mod_buffer = []
for i in range(len(buffer)):
    mod_buffer.append(buffer[i].lower())
print(mod_buffer)
char_dict = {}
for i in mod_buffer:
    if i not in char_dict.keys():
        char_dict.update({i: 1})
    elif i in char_dict.keys():
        char_dict.update({i: int(char_dict[i]) + 1})
print(char_dict)
print('this point')
vl_list = []
for i in char_dict.values():
    if i not in vl_list:
        vl_list.append(i)
    elif i in vl_list:
        continue
vl_list = sorted(vl_list)

list_by_value = []
for x in range(len(vl_list)):
    temp = []
    for y in char_dict.keys():
        if char_dict[y] == vl_list[x]:
            temp.append(y)
    list_by_value.append({str(vl_list[x]):temp})
# print(list_by_value)

result = []
for x in list_by_value:
    keys = list(x.keys())
    key = keys[0]
    result.append({key: sorted(x[key])})
print(result)
output = ''
for x in range(len(result) - 1, -1, -1):
    this_one = result[x]
    keys = list(this_one.values())[0]
    values = list(this_one.keys())
    value = values[0]
    for y in keys:
        output = output + y + '->' + str(value) + '\n'
stream = open(dest, 'wt')
stream.write(output)
stream.close()