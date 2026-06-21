import logging

logger = logging.getLogger()
logger.setLevel(logging.INFO)
    # logger.info('Event: %s', event)

import base64
import cgi
import io
import json
from http import HTTPStatus

def lambda_handler(event, context):
    logger.info('Event: %s', event)
    try:
        ########## Check if the data is base64 encoded and decode if necessary ##########
        # if event.get('isBase64Encoded', False):
        #     post_data = base64.b64decode(event['body'])
        # else:
        #     post_data = event['body'].encode('utf-8')
        # the body is always Base64 encoded due to AWS API Gateway despite it's original binary
        post_data = base64.b64decode(event['body'])

        ########## Extract the boundary from the Content-Type header ##########
        content_type_header = event['headers']['content-type']
        _, params = cgi.parse_header(content_type_header)
        boundary = params.get('boundary')
        
        ########## If the boundary is not found, return a 400 Bad Request ##########
        if not boundary:
            return {
                'statusCode': HTTPStatus.BAD_REQUEST,
                'body': json.dumps({'message': 'Boundary parameter not found in Content-Type header.'})
            }

        # Use BytesIO to handle the decoded content
        stream = io.BytesIO(post_data)
        
        ########## Parse the multipart/form-data ##########
        multipart_data = cgi.parse_multipart(stream, {'boundary': boundary.encode('utf-8')})

        ########## Get the file content from the multipart data ##########
        if 'file' in multipart_data:
            file_content = multipart_data['file'][0]

            # Encode the file content in base64
            base64_encoded_file_content = base64.b64encode(file_content).decode('utf-8')

            # Return the file content as a base64-encoded string
            return {
                'statusCode': HTTPStatus.OK,
                'headers': {
                    'Content-Type': 'image/jpeg'  # Assuming the file is a JPEG image
                },
                'isBase64Encoded': True,
                'body': base64_encoded_file_content
            }
        else:
            return {
                'statusCode': HTTPStatus.BAD_REQUEST,
                'body': json.dumps({'message': 'No file content received or the data was not in the expected format.'})
            }
    except Exception as e:
        # Return a 500 Internal Server Error with the exception message
        return {
            'statusCode': HTTPStatus.INTERNAL_SERVER_ERROR,
            'body': json.dumps({'message': 'An error occurred while processing the file.', 'error': str(e)})
        }
        
################################################################################