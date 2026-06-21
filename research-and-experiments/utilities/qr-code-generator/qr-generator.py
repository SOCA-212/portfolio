import qrcode
import base64
from io import BytesIO

# The data you want to store
data = "2403281003"

# Create qr code instance
qr = qrcode.QRCode(
    version = 1,
    error_correction = qrcode.constants.ERROR_CORRECT_H,
    box_size = 10,
    border = 4,
)

# Add data
qr.add_data(data)
qr.make(fit=True)

# Create an image from the QR Code instance
img = qr.make_image()

# Save the image to a BytesIO object
buffer = BytesIO()
img.save(buffer, format='PNG')

# Get the base64 representation
img_base64 = base64.b64encode(buffer.getvalue()).decode()

# Now img_base64 contains the base64 representation of the QR code image
print(img_base64)