import requests
import json
from io import BytesIO
from PIL import Image

# Define the API Gateway URL and the target Lambda function
api_gateway_url = 'https://b5u7ucbigtpblu4itxnilw6kvi0kmjqv.lambda-url.ap-southeast-1.on.aws/'

# Specify the file path and the field name in the form
file_path = 'C:\\Users\\v2122\\Desktop\\Project\\AWS\\dir\\AWS.jpg'

with open(file_path, 'rb') as file:
    # Include the filename and content type in the files dictionary
    files = {
        'text': ('textName', 'textContent', 'text/plain'),
        'file': ('AWS.jpg', file, 'image/jpeg')
        }
    response = requests.post(api_gateway_url, files=files)
    
    if response.status_code == 200:
        print(response.status_code)
        # print(response.status_code, response.content, sep=' ')

        # Assuming 'response.content' contains the binary data of the file
        file_content = response.content

        # Specify the path where you want to save the file
        save_path = 'C:\\Users\\v2122\\Desktop\\Project\\AWS\\dir\\Received_AWS.jpg'

        # Write the binary data to a file
        with open(save_path, 'wb') as file:
            file.write(file_content)
        image = Image.open(BytesIO(file_content))
        image.show()
    else:
        print(response.status_code, response.content, sep=' ')

