import socket
from datetime import datetime
from PIL import Image
import zpl
import io
from zebrafy import ZebrafyZPL

IMG_PATH = 'C:\\Users\\V2122\\OneDrive - KDDI Viet Nam\\Desktop\\Project\\INOAC. irep\\new od\\Source code\\Printing'


def start_server():
    # Create a socket object
    server_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)

    # Get local machine name
    host = socket.gethostname()

    port = 9999

    # Bind to the port
    server_socket.bind((host, port))

    # Queue up to 5 requests
    server_socket.listen(5)

    while True:
        # Establish a connection
        client_socket, addr = server_socket.accept()

        print(datetime.now().strftime('%y-%m-%d %H:%M:%S'), "Got a connection from %s" % str(addr), 'Message (bytes): ', client_socket.recv(1024).decode())

        pil_images = ZebrafyZPL(client_socket.recv(1024).decode()).to_images()

        for count, pil_image in enumerate(pil_images):
            pil_image.save(f"{IMG_PATH}\\output_{count}.png", "PNG")

        # Send a thank you message to the client
        message = 'Thank you for connecting'+ "\r\n"
        client_socket.send(message.encode())

        # Close the connection
        client_socket.close()

if __name__ == '__main__':
    start_server()
