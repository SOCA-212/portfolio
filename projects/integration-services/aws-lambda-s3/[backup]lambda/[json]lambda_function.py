import json

def lambda_handler(event, context):
    
    body = {}
    for x, y in event.items():
        # if x == 'body':
        body[x] = y
            # body = y

    # Create the response
    response = {
        'statusCode': 200,
        'body': body
    }

    return response