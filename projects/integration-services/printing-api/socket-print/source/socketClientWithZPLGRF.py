# from zplgrf import GRF
import os
import socket
from zebrafy import ZebrafyPDF
from zebrafy import ZebrafyImage
from zebrafy import ZebrafyZPL

os.chdir('C:/Users/ChuVP/Desktop/socketPrint/')

# PDF_PATH = 'C:\\Users\\V2122\\OneDrive - KDDI Viet Nam\\Desktop\\Project\\INOAC. irep\\new od\\Source code\\Printing\\New Microsoft Excel Worksheet.pdf'
# IMG_PATH = 'C:\\Users\\V2122\\OneDrive - KDDI Viet Nam\\Desktop\\Project\\INOAC. irep\\new od\\Source code\\Printing\\New Bitmap Image.png'
# Open the PDF file
# with open(PDF_PATH, 'rb') as pdf:
#     # Convert the PDF to a GRF image and then to ZPL
#     pages = GRF.from_pdf(pdf.read(), 'DEMO')
#     for grf in pages:
#         grf.optimise_barcodes()
#         ZPL_COMMAND = grf.to_zpl()


#############PDF to Bytes to ZPL string#############
# with open('source.pdf', 'rb') as pdf:
#     # Convert the PDF to ZPL
#     zpl_string = ZebrafyPDF(pdf.read()).to_zpl()

# # Save the ZPL code to a file
# with open('output.zpl', 'w') as zpl:
#     zpl.write(zpl_string)

#############Image to Bytes to ZPL string#############

# with open("source.png", "rb") as image:
#     zpl_string = ZebrafyImage(image.read()).to_zpl()

# with open("output.zpl", "w") as zpl:
#     zpl.write(zpl_string)


#############ZPL string to PDF#############
with open("source.zpl", "r") as zpl:
    pdf_bytes = ZebrafyZPL(zpl.read()).to_pdf()

with open("output.pdf", "wb") as pdf:
    pdf.write(pdf_bytes)



#############ZPL string to Image#############
# with open("source.zpl", "r") as zpl:
#     pil_images = ZebrafyZPL(zpl.read()).to_images()
#     for count, pil_image in enumerate(pil_images):
#         pil_image.save(f"output_{count}.png", "PNG")

# # create socket
# s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)

# # IP and port of your printer
# TCP_IP = socket.gethostname()
# TCP_PORT = 9999

# # establish connection
# s.connect((TCP_IP, TCP_PORT))
# # send ZPL command
# s.send(zpl_string.encode())
# # close connection
# s.close()
