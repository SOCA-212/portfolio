from os import strerror

path = 'C:\\Users\\V2122\\OneDrive - KDDI Viet Nam\\Desktop\\Project\\PCAP\M4\\LAB01input.txt'

stream = open(path, 'rt')

buffer = stream.read()
buffer = buffer.replace(' ', '')
mod_buffer = []
for i in range(len(buffer)):
    mod_buffer.append(buffer[i].lower())
char_dict = {}
for i in mod_buffer:
    if i not in char_dict.keys():
        char_dict.update({i: 1})
    if i in char_dict.keys():
        char_dict.update({i: int(char_dict[i]) + 1})
for i in sorted(char_dict.keys()):
    print(i, '->', char_dict[i])