from flask import Flask, request, Response
import json

app = Flask(__name__)

@app.route('/run-script', methods=['POST'])
def run_script():
    # Import your script
    import your_script

    try:
        # Try to run your script
        result = your_script.run()

        # If successful, create a 200 (OK) response
        response = Response(
            response=json.dumps(result),  # Convert the result to a JSON string
            status=200,  # HTTP status code
            mimetype='application/json'  # MIME type of the response
        )
    except Exception as e:
        # If there's an error, create a 500 (Internal Server Error) response
        response = Response(
            response=str(e),  # Send the error message as the response
            status=500,  # HTTP status code
            mimetype='text/plain'  # MIME type of the response
        )

    return response
