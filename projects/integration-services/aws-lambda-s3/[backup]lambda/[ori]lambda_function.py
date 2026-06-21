import json

def lambda_handler(event, context):
    # TODO implement
    
    return {
        'statusCode': 200,
        'body': json.dumps("Hello, this is Vuong's Lambda!")
    }
