from os import strerror

path = 'C:\\Users\\V2122\\OneDrive - KDDI Viet Nam\\Desktop\\Project\\PCAP\\M4\\file.bin'
data1 = bytearray(10)
data2 = bytearray(8)

for i in range(0, len(data1)):
    data1[i] = 10 - i

file = open(path, 'wb')
file.write(data1)
file.close()

file = open(path, 'rb')
file.readinto(data2)
file.close()

for i in data2:
    print(i)