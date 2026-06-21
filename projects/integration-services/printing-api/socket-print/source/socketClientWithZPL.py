import socket
import os
from PIL import Image
import zpl

#################Prepare ZPL Code#################


l = zpl.Label(60,60)
height = 0
l.origin(0,0)
l.write_text("Problem?", char_height=10, char_width=8, line_width=60, justification='C')
l.endorigin()

height += 13
image_width = 5
l.origin((l.width-image_width)/2, height)
image_height = l.write_graphic(
    Image.open(os.path.join(os.path.dirname(zpl.__file__), 'trollface-large.png')),
    image_width)
l.endorigin()

height += image_height + 5
l.origin(10, height)
l.barcode('U', '07000002198', height=70, check_digit='Y')
l.endorigin()

l.origin(32, height)
l.barcode('Q', 'https://github.com/cod3monk/zpl/', magnification=5)
l.endorigin()

height += 20
l.origin(0, height)
l.write_text('Happy Troloween!', char_height=5, char_width=4, line_width=60,
             justification='C')
l.endorigin()

print(l.dumpZPL())
# l.preview()

#################Start Socket Client#################

def start_client():
    # Create a socket object
    client_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)

    # Get local machine name
    host = socket.gethostname()

    port = 9999

    # Connection to hostname on the port
    client_socket.connect((host, port))
    msg = l.dumpZPL()
    client_socket.send(msg.encode())

    # Receive no more than 1024 bytes
    message = client_socket.recv(1024)

    print(message.decode())

    # Close the connection
    client_socket.close()

if __name__ == '__main__':
    start_client()