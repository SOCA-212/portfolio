# Version 1.2

from pymodbus.client.tcp import ModbusTcpClient
from pymodbus.client.serial import ModbusSerialClient
from pymodbus.constants import Endian
from pymodbus.payload import BinaryPayloadDecoder
import serial

class MODBUS_TCP:
    def __init__(self, IPAddr: str, PortNo: str):
        # Init Function will initiate Modbus via TCP IP Connection        
        self.IPAddr = IPAddr
        self.PortNo = PortNo
        self.Client = ModbusTcpClient(host=self.IPAddr, port=self.PortNo)

    def ReadAddr(self, ReadAddress):
        # ReadAddr Function will return value from PLC Register
        try:
            self.Client.connect()
            result = self.Client.read_holding_registers(address=ReadAddress, count=4)
            decode = BinaryPayloadDecoder.fromRegisters(result.registers, Endian.Big, wordorder=Endian.Little)
            RegisterValue = decode.decode_32bit_int()
            self.Client.close()
            return RegisterValue
        except Exception:
            pass

    def WriteAddr(self, WriteAddress, WriteValue):
        # WriteAddr Function will write the value to PLC Register
        self.Client.connect()
        self.Client.write_register(address=WriteAddress, value=WriteValue)
        self.Client.close()

class MODBUS_Serial:
    def __init__(self, Port: str, BaudRate: int, StopBit: int, Parity: str, ByteSize: int):
        self.Port = Port
        self.BaudRate = BaudRate
        self.StopBit = StopBit
        self.Parity = Parity
        self.ByteSize = ByteSize
        self.Client = ModbusSerialClient(port=self.Port, baudrate=self.BaudRate, parity=self.Parity, StopBit= self.StopBit, bytesize=self.ByteSize )
    
    def ReadAddr(self, ReadAddress: int, Slave: int):
        # ReadAddr Function will return value from PLC Register
        self.Client.connect()
        result = self.Client.read_holding_registers(address=ReadAddress, slave=Slave, count=4)
        decode = BinaryPayloadDecoder.fromRegisters(result.registers, Endian.Big, wordorder=Endian.Little)
        RegisterValue = decode.decode_32bit_int()
        self.Client.close()
        return RegisterValue
    
    def WriteAddr(self, WriteAddress: int, WriteValue):
        # WriteAddr Function will write the value to PLC Register
        self.Client.connect()
        self.Client.write_register(address=WriteAddress, value=WriteValue)
        self.Client.close()

class NOPROCEDURE_Serial:
    def __init__(self, Port: str, BaudRate: int, StopBit: int, Parity: str, ByteSize: int):
        self.Port = Port
        self.BaudRate = BaudRate
        self.StopBit = StopBit
        self.Parity = Parity
        self.ByteSize = ByteSize

    def Begin(self):
        self.Client = serial.Serial(
            port= self.Port,
            baudrate= self.BaudRate,
            parity=self.Parity,
            stopbits=self.StopBit,
            bytesize=self.ByteSize,
            timeout=0
        )

    def GetData_WithTimeOut(self, TimeOut ):
        
        RunTime = 0
        while True:
            self.Client.flush()
            data = self.Client.read(6)
            if len(data) > 0 and len (data) == 4:
                return (data[1] << 8) | data[0]
                break

            if RunTime == TimeOut:
                return None
                print("Data Get TimeOut")
                print(RunTime)
                self.Client.close()
                break
            RunTime = RunTime + 1
    
    def GetData (self):
        while True:
            self.Client.flush()
            data = self.Client.read(6)
            if len(data) > 0 and len (data) == 4:
                return (data[1] << 8) | data[0]
                break

    def Close(self):
        self.Client.close()
