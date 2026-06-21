import qrcode
import io
from CException import *

def encode(data):
    try:
        qr = qrcode.QRCode(
            version=1,  # controls the size of the QR Code (1 is the smallest)
            error_correction=qrcode.constants.ERROR_CORRECT_L,
            box_size=10,  # size of each box in pixels
            border=4,  # thickness of the border (minimum is 4 for QR Codes)
        )
        qr.add_data(data)
        qr.make(fit=True)
        img = qr.make_image(fill_color="black", back_color="white")

        buffer = io.BytesIO()
        img.save(buffer, format="PNG")

        return buffer.getvalue()
    except Exception:
        raise QRException(data)

if __name__ == '__main__':
    print(encode('241022-001'))