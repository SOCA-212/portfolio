import socket

# IP and port of your printer
TCP_IP = socket.gethostname()
TCP_PORT = 9999

# ZPL command(s)
ZPL_COMMAND = "^XA^FO0,30^A0N,50,50^FDHello, World!^FS^XZ"

# create socket
s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
# establish connection
s.connect((TCP_IP, TCP_PORT))
# send ZPL command
s.send(ZPL_COMMAND.encode())
# close connection
s.close()
