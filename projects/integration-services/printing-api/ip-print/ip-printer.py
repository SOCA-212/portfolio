import socket
MY_PATH = 'C:\\Users\\V2122\\OneDrive - KDDI Viet Nam\\Desktop\\Project\\INOAC. irep\\new od\\Source code\\OK.docx'
PRINTER_IP = "192.168.1.100"
def print_to_ip_printer(ip_address, file_path):
    # Create a socket object
    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as sock:
        # Connect to the printer
        sock.connect((ip_address, 9100))  # port 9100 is commonly used for printers

        # Open the file in binary mode
        with open(file_path, "rb") as f:
            # Read the file and send it to the printer
            sock.sendall(f.read())

try:
    print_to_ip_printer(PRINTER_IP, MY_PATH)
except Exception as exc:
    print('Error: ', exc)