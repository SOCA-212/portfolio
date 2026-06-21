from pymodbus.server import StartTcpServer
from pymodbus.datastore import ModbusSequentialDataBlock, ModbusDeviceContext, ModbusServerContext
import threading
import time
import random
import nest_asyncio

# Create datastore
store = ModbusDeviceContext(
    hr=ModbusSequentialDataBlock(0, [0]*10)
)

context = ModbusServerContext(devices=store, single=True)

def update_register():
    while True:
        value = random.randint(20, 40)
        # context[0].setValues(3, 0, [value])  # FC3 = holding register
        context[0].setValues(3, 0, [
            random.randint(20, 40),   # temperature
            random.randint(100, 200), # pressure
            random.randint(0, 1)      # status
        ])
        print(f"Updated temperature: {value}")
        time.sleep(2)


# StartTcpServer(context, address=("0.0.0.0", 5020))

if __name__ == '__main__':
    threading.Thread(target=update_register, daemon=True).start()
    nest_asyncio.apply()
    StartTcpServer(context, address=("0.0.0.0", 5020))