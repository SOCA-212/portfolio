path = 'C:\\Users\\V2122\\OneDrive - KDDI Viet Nam\\Desktop\\Project\\PCAP\M4\\M4quiz.png'
try:
    stream = open(path, "rb")
    # image = bytearray()
    # stream.readinto(image)
    image = bytearray(stream.read())
    stream.close()
except IOError:
    print("failed")
else:
    print("success")