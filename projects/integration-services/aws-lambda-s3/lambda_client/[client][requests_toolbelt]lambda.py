from requests_toolbelt.multipart import decoder
import os
from io import BytesIO
import base64
import json

os.chdir('C:\\Users\\v2122\\Desktop\\Project\\AWS\dir\\')

with open('dFile.txt', 'rt') as dFile:
    # Parse multipart/form-data
    dText = dFile.read()
    print('dText: ', dText)

    dJson = json.loads(dText)
    print('dJson: ', dJson)

    boundary = dJson['boundary']
    print('boundary: ', boundary)
    post_data_base64 = dJson['post_data'].encode('utf-8')
    print('post_data_base64: ', post_data_base64)
    print('post_data_base64 Type: ', type(post_data_base64))

    post_data = base64.b64decode(post_data_base64) # --> raw message type bin
    print('post_data: ', post_data)
    print('post_data Type: ', type(post_data))
    dIO = BytesIO(post_data)
    print('dIO: ', dIO)

    # m = cgi.parse_multipart(dIO, {'boundary': boundary.encode('utf-8')})

    # print('m: ', len(m))

    # Decode the multipart data
    multipart_data = decoder.MultipartDecoder(post_data, f'multipart/form-data; boundary={boundary}')

    # print('multiparts: ', multipart_data.parts)
    # Iterate over each part
    for part in multipart_data.parts:
        print('part_dict', part.__dict__)
        print('headers_len', len(part.headers))
        # # Disposition info contains the name and filename
        disposition_info = part.headers[b'Content-Disposition'].decode()
        # print('disposition_info_Type: ', type(disposition_info))
        # # Check if this part is the text content
        # if 'name="text"' in disposition_info:
        #     text_content = part.text
        #     print(f'Text content: {text_content}')
        
        # # Check if this part is the file content
        # elif 'name="file"' in disposition_info:
        #     # Extract the filename
        #     filename = disposition_info.split('filename="')[1].split('"')[0]
        #     # Save the file content to a local file
        #     with open(filename, 'wb') as file:
        #         file.write(part.content)
        #     print(f'File saved as: {filename}')