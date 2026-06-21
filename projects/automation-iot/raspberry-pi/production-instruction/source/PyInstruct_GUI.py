#*********************************************************************************
#                               RELEASE NOTE
# Version 1.1 Intial release (internal)
# Version 1.2 Edit Performance issue (internal)
# Version 1.3 Edit add Field Memory Read
# Version 1.4 Update Button Up, Down
# Version 1.5 Adjust GUI Coodinator, Separate FilePath
#
#*********************************************************************************
from tkinter import *
from tkinter import filedialog, messagebox, ttk
import os, json
from PyInstruct_Conn import *
import threading, multiprocessing
from PIL import Image, ImageTk
ConfigFilePath = "/home/pi/Desktop/PyInstruct/Config.json"

class MainWindow:
    Version = "1.5"
    DEBUG = False
    global ToC
    PLC_Value= 0
    def __init__(self, master, geometry: str, title: str) -> None:
        self.master = master
        self.master.title(title)
        self.master.geometry(geometry)
        self.master.update_idletasks()
        self.master.resizable(width=False, height=False)
        
        #For Debuging
        if self.DEBUG == True:
            print("======MAINWINDOWS __init__()======")
            print(f"Windows Width: {self.master.winfo_width()}\nWindows Height:{self.master.winfo_height()}\n")

        # Init Menubar
        self.MenuBar()

        # Init Button
        self.Btn_Up = Button(master=self.master, 
                             text="Up", 
                             command=lambda : self.Button_On_Press(2),
                             width=5)
        self.Btn_Up.place(x=self.master.winfo_width()/2 - 70, y = self.master.winfo_height() - 90)

        self.Btn_Down = Button(master=self.master, 
                             text="Down", 
                             command=lambda : self.Button_On_Press(1),
                             width=5)
        self.Btn_Down.place(x=self.master.winfo_width()/2 + 5, y = self.master.winfo_height() - 90)
        
        # Init Canvas
        self.PDFCanvas = Canvas(master = self.master,
                                width = self.master.winfo_width() - 25,
                                height = self.master.winfo_height() - 50,
                                bg='gray', border=True, borderwidth=1)
        self.PDFCanvas.update_idletasks()
        #For Debuging
        if self.DEBUG == True:
            print(f"Canvas Width: {self.master.winfo_width() -25}\nCanvas Height: {self.master.winfo_height() - 50}\n")


    def MenuBar(self):
        MenuBar = Menu(master=self.master)
        self.master.configure(menu=MenuBar)
        SettingMenu = Menu(MenuBar)
        MenuBar.add_cascade(label="Setting", menu=SettingMenu)

        def Connection_Setting():
            if self.DEBUG == True:
                print("======MenuBar======")
                print("Call Connection_Setting()\n")
            Setup.Connection(self)

        def PDF_Setting():
            if self.DEBUG == True:
                print("======MenuBar======")
                print("Call PDF_Setting()\n")
            Setup.PDF(self)

        def About():
            if self.DEBUG == True:
                print("======MenuBar======")
                print("Call About()\n")
            Setup.About(self)

        SettingMenu.add_command(label="Connection", command=Connection_Setting)
        #SettingMenu.add_command(label="PDF", command=PDF_Setting)
        SettingMenu.add_separator()
        SettingMenu.add_command(label="About", command=About)

    def StatusUpdate(self, message = "Status: "):
        L_StatusMainWindows = Label(master = self.master,
                                    text = message,
                                    relief = SUNKEN,
                                    bd = 1,
                                    #state=DISABLED
                                    )
        #L_StatusMainWindows.grid(column=0, row=3,columnspan=2, sticky=W+E)
        
        L_StatusMainWindows.place(x= 0, 
                                  y = self.master.winfo_height() - 20,
                                  width=self.master.winfo_width(),
                                  )
        L_StatusMainWindows.propagate(0)

    def PLC_Read(self):
        if self.DEBUG == True:
            print("======PLC_Read======\n")
        # open the json file
        try:
            f = open(ConfigFilePath)
            ConfigValues = json.load(f)
            f.close()

            # if LAN Connection is Selected
            if ConfigValues["Config"]["ConnMethod_Active"]["LAN"] == 1:
                #For Debuging
                if self.DEBUG == True:
                    print("Active Connection: LAN")
                
                PLC_TCP = MODBUS_TCP(ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["IP"],
                                    ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["Port"])                
                PLCValue = PLC_TCP.ReadAddr((ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["Register"])) #hardcode read only from D0
                if self.DEBUG == True:
                    print(f'PLC IP Addr:    {ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["IP"]}') 
                    print(f'PLC Port:       {ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["Port"]}')
                    print(f'PLC Register:   {ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["Register"]}')
                    print(f'PLC data -->    {PLCValue}\n')
                self.PLC_Value = PLCValue
                return PLCValue
                
            # IF Serial Connection is Selected
            if ConfigValues["Config"]["ConnMethod_Active"]["Serial"] == 1:
                #For Debuging
                if self.DEBUG == True:
                    print("Active Connection: Serial")
                
                # If modbus is selected:
                PLC_SERIAL = MODBUS_Serial(Port= ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Port"],
                                        BaudRate = ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["BaudRate"],
                                        StopBit = ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["StopBit"],
                                        Parity = ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Parity"],
                                        ByteSize=ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["ByteSize"])

                PLCValue = PLC_SERIAL.ReadAddr(
                    ReadAddress=ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Register"],
                    Slave=ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["SlaveID"]
                )
                #For Debuging
                if self.DEBUG == True:
                    print("Mode: Modbus is selected")
                    print(f'Connect on Port:    {ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Port"]}')
                    print(f'Baud Rate:          {ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["BaudRate"]}')
                    print(f'Stop bit:           {ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["StopBit"]}')
                    print(f'Parity:             {ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Parity"]}')
                    print(f'Byte Size:          {ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["ByteSize"]}')
                    print(f'PLC data-->         {PLCValue}\n')
                self.PLC_Value = PLCValue
                return PLCValue
        except Exception as e:
            print("Error:")
            print(e)
        
    def PDF_Show(self, ImageByte):
        self.PDFCanvas.destroy()
        self.PDFImgPage = ImageTk.PhotoImage(ImageByte)
        self.PDFCanvas = Canvas(master = self.master,
                                width = int(self.master.winfo_width() - 25),
                                height = int(self.master.winfo_height() - 120),
                                bg='gray', border=True, borderwidth=1)
        self.PDFCanvas.create_image(0,0, anchor=N+W, image=self.PDFImgPage)

        # Update ScrollBar
        self.ScrollY = ttk.Scrollbar(master=self.master, 
                                     orient=VERTICAL,
                                     command=self.PDFCanvas.yview)
        self.ScrollY.grid(row=0, column=1, sticky=N+S)
        
        self.ScrollX = ttk.Scrollbar(master=self.master,
                                     orient=HORIZONTAL,
                                     command=self.PDFCanvas.xview)
        self.ScrollX.grid(row=1, column=0, sticky=W+E)

        self.PDFCanvas.configure(yscrollcommand=self.ScrollY.set,
                                 xscrollcommand=self.ScrollX.set)
        
        self.PDFCanvas.bind('<Configure>',
                            lambda e: self.PDFCanvas.configure(scrollregion=self.PDFCanvas.bbox('all')))

        self.PDFCanvas.grid(row=0, column=0)

    def Button_On_Press(self, Function: int):
        if Function == 1:
            self.PDFCanvas.yview_scroll(2,'units')
        elif Function == 2:
            self.PDFCanvas.yview_scroll(-2,'units')    
        pass        
    
class Setup:
    def __init__(self) -> None:
        pass
    
    def Connection(self, geometry = "390x260+50+50"):
        
        #For Debuging
        if MainWindow.DEBUG == True:
            print("======Connection Setting Windows======")  
        
        Conn_SettingWindow = Toplevel()
        
        #init Status Variable:
        Status = StringVar()

        try:
            f = open(ConfigFilePath)
            ConfigValues = json.load(f)
            f.close()
            Status.set("Status: ")
        except Exception as e:
            Status.set("Status: Cannot open Json setup file")
        

        Conn_SettingWindow.geometry(geometry)
        Conn_SettingWindow.update_idletasks()
        Conn_SettingWindow.title("Connection Setting")
        Conn_SettingWindow.resizable(width=False, height=False)

        # Create Left Frame
        LeftFrame = Frame(Conn_SettingWindow, 
                          width=100, 
                          height=Conn_SettingWindow.winfo_height()-20)
        LeftFrame.grid(row=0, column=0, sticky='W')
        LeftFrame.grid_propagate(0)

        # Create Right Frame
        RightFrame = Frame(Conn_SettingWindow, 
                           width=300, 
                           height=Conn_SettingWindow.winfo_height()-20)
        RightFrame.grid(row=0, column=1, sticky='W')
        RightFrame.grid_propagate(0)
        RightFrame.update_idletasks()
        LF_Configuration = LabelFrame(master=RightFrame, 
                                      text="Configuration", 
                                      width=RightFrame.winfo_width()-10, 
                                      height=RightFrame.winfo_height()-15)
        LF_Configuration.grid(row=0, column=0, pady=10)
        LF_Configuration.grid_propagate(0)

        #Create Status Bar
        L_Status = Label(master=Conn_SettingWindow, 
                         textvariable=Status, 
                         relief=SUNKEN, 
                         state='disabled', 
                         bd=1, 
                         anchor=W)
        L_Status.grid(row=1, column=0, columnspan=2 , sticky=W+E)

        def LAN_Setup():
            # Clear all Widgets
            for i in LF_Configuration.winfo_children():
                i.destroy()

            # Clear the status
            Status.set("Status:")

            #Function do Number validation
            def Num_Validation(value):
                if value.isdigit():
                    return True
                elif value == "":
                    return True
                else:
                    return False
            
            #Function do IP validate xxx.xxx.xxx.xxx
            def IPAddr_Validation(value):
                BannedChar = "0123456789."
                if any(c in BannedChar for c in value):
                    return True
                elif value == "":
                    return True
                else:
                    return False

            NumValidate = Conn_SettingWindow.register(Num_Validation)
            IPValidate = Conn_SettingWindow.register(IPAddr_Validation)

            #Init Variable
            IPAdd = StringVar()
            IPAdd.set(ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["IP"])
            Port = StringVar()
            Port.set(ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["Port"])
            Mem = IntVar()
            Mem.set(ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["Register"])
            #Setup IP Address Label and Entry
            L_IP = Label(master=LF_Configuration, text="PLC IP")
            L_IP.place(x=10, y=10)
            E_IP = Entry(master=LF_Configuration, 
                         textvariable=IPAdd, 
                         validate="key", 
                         validatecommand=(IPValidate, "%P"),
                         font=("Segoe 10"), width=21)
            E_IP.place(x=75, y=10)

            #Setup Port Label and entry
            L_Port = Label(master=LF_Configuration, text="PLC Port")
            L_Port.place(x=10, y=35)
            E_Port = Entry(master=LF_Configuration, 
                           textvariable=Port, 
                           validate="key", 
                           validatecommand=(NumValidate, "%P"),
                           font=("Segoe 10"), width=10)
            E_Port.place(x=75, y=35)

            #Setup Mem Test Label and Entry
            L_Mem = Label(master=LF_Configuration, text="PLC Mem")
            L_Mem.place(x=10, y =60)
            
            E_Mem = Entry(master=LF_Configuration, 
                          textvariable=Mem, validate="key", 
                          validatecommand=(NumValidate, "%P"), 
                          width=5, font=("Segoe 10"))
            E_Mem.place(x=75, y=60)
            
            #Setup Mem read Label and Entry
            L_Read = Label(master=LF_Configuration, text="Read")
            L_Read.place(x=140, y=60)
            MemValue = IntVar()
            E_Mem = Entry(master=LF_Configuration, 
                          textvariable=MemValue, 
                          validate="key", 
                          validatecommand=(NumValidate, "%P"), 
                          width=8, font=("Segoe 10"), 
                          state='disabled')
            E_Mem.place(x=190, y=60)    

            #Test Connection Function
            def Test_Connection():
                #Get Configuration from Json File
                with open(ConfigFilePath) as f:
                    ConfigValues = json.load(f)
                    f.close()
                #Init instance PLC_TCP to for testing via Ethernet cable
                PLC_TCP = MODBUS_TCP(ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["IP"],
                                    ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["Port"])
                try: #if sucessfully connected
                    MemValue.set(PLC_TCP.ReadAddr(ReadAddress = Mem.get()))
                    Status.set("Status: Read Sucessfully !")
                except : #inform error if connection ran into problem!
                    Status.set("Status: Failed to connnect. Check IP, Port and LAN Cable")
            
            #setup Test LAN Connection Button
            B_TestConn = Button(master=LF_Configuration, text="Test", command=Test_Connection, width=10)
            B_TestConn.place(x=30, y=165)

            #Save LAN Connection Function
            def Save_Connection():
                ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["IP"] = IPAdd.get()
                ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["Port"] = Port.get()
                ConfigValues["Config"]["ConnMethod_Config"]["LAN"]["Register"] = Mem.get()
                #Select LAN as Connection Method
                ConfigValues["Config"]["ConnMethod_Active"]["LAN"] = 1
                ConfigValues["Config"]["ConnMethod_Active"]["Serial"] = 0

                #Write the setup LAN
                with open(ConfigFilePath, 'w') as f:
                    json.dump(ConfigValues, f)
                    f.close()
                    Status.set("Status: Saved Sucessfully!")
            
            #Setup Save connection button
            B_SaveConn = Button(master=LF_Configuration, text="Save", command=Save_Connection, width=10)
            B_SaveConn.place(x=150, y=165)


        def Serial_Setup():
            #For Debuging
            if MainWindow.DEBUG == True:
                print("======Serial_Setup======")  

            #Clean Field of previous Setting session
            for i in LF_Configuration.winfo_children():
                i.destroy()
            #Clear the status
            Status.set("Status: ")
            #init variable
            Port = StringVar()
            Port.set(ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Port"])
            BaudRate = IntVar()
            BaudRate.set(ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["BaudRate"])
            StopBit = IntVar()
            StopBit.set(ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["StopBit"])
            Parity = StringVar()
            Parity.set(ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Parity"])
            ByteSize = IntVar()
            ByteSize.set(ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["ByteSize"])
            SlaveID = IntVar()
            SlaveID.set(ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["SlaveID"])
            Mem = IntVar()
            Mem.set(ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Register"])

            def NumOnly(value):
                if value.isdigit():
                    return True
                elif value == "":
                    return True
                else:
                    return False
            
            def CharNum(value):
                BannedChar = "`~!@#$%^&*()_+-=\\,<>?.:;\'\"| "
                if any(c in BannedChar for c in value):
                    return False
                elif value == "":
                    return True
                else:
                    return True

            NumValidate = Conn_SettingWindow.register(NumOnly)
            CharNumValidate = Conn_SettingWindow.register(CharNum)
            
            #Setup Port Label and Entry
            L_Port = Label(master=LF_Configuration, text="Port")
            L_Port.place(x=10, y=10)
            E_Port = Entry(master=LF_Configuration, 
                           textvariable=Port, validate="key", 
                           validatecommand=(CharNumValidate, "%P"),
                           font=("Segoe 10"), width=25)
            E_Port.place(x=55, y=10)

            #Setup Baud Label and Entry
            L_Baud = Label(master=LF_Configuration, text="Baud")
            L_Baud.place(x=10, y=42)
            Baud_list = [4800, 9600, 14400, 19200, 38400, 57600, 115200]
            OM_Baud = OptionMenu(LF_Configuration, BaudRate, *Baud_list)
            OM_Baud.config(width=5)
            OM_Baud.place(x=55, y=37)

            #Setup StopBit Label and Entry
            L_Stop = Label(master=LF_Configuration, text="Stop Bit")
            L_Stop.place(x=145, y=42)
            StopBit_List = [1,2]
            OM_StopBit = OptionMenu(LF_Configuration, StopBit, *StopBit_List)
            OM_StopBit.config(width=3)
            OM_StopBit.place(x=210, y=37)

            #Setup Parity Label and Entry
            L_Parity = Label(master=LF_Configuration, text="Parity")
            L_Parity.place(x=10, y=72)
            Parity_list = ["N", "O", "E"]
            OM_Parity = OptionMenu(LF_Configuration, Parity, *Parity_list)
            OM_Parity.config(width=5)
            OM_Parity.place(x=55, y= 67)

            #Setup ByteSize Label and Entry
            L_ByteSize = Label(master=LF_Configuration, text="Byte Size")
            L_ByteSize.place(x=145, y=72)
            ByteSize_list = [8,7]
            OM_ByteSize = OptionMenu(LF_Configuration, ByteSize, *ByteSize_list)
            OM_ByteSize.config(width=3)
            OM_ByteSize.place(x=210, y =67)

            #Setup SlaveID Label and Entry
            L_SlaveID = Label(master=LF_Configuration, text="Slave")
            L_SlaveID.place(x=10, y=102)
            E_SlaveID = Entry(master=LF_Configuration, 
                              textvariable=SlaveID, 
                              validate="key", 
                              validatecommand=(NumValidate, "%P"), 
                              width=7, font=("Segoe 10") )
            E_SlaveID.place(x=55, y=102)

            #Setup Mem Test Label and Entry
            L_Mem = Label(master=LF_Configuration, text="Mem")
            L_Mem.place(x=10, y =130)
            E_Mem = Entry(master=LF_Configuration, 
                          textvariable=Mem, 
                          validate="key", 
                          validatecommand=(NumValidate, "%P"), 
                          width=7, font=("Segoe 10"))
            E_Mem.place(x=55, y=130)
            
            #Setup Mem read Label and Entry
            L_Read = Label(master=LF_Configuration, text="Read")
            L_Read.place(x=145, y=130)
            MemValue = IntVar()
            E_Read = Entry(master=LF_Configuration, 
                           textvariable=MemValue, 
                           validate="key", 
                           validatecommand=(NumValidate, "%P"), 
                           width=7, font=("Segoe 10"), 
                          state='disabled')
            E_Read.place(x=210, y=130)

            #Test Serial Connection Function
            def Test_Connection(TimeOut):
                #Get Configuration from Json File
                with open(ConfigFilePath) as f:
                    ConfigValues = json.load(f)
                    f.close()
                PLC_Serial = MODBUS_Serial(Port= ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Port"],
                                           BaudRate = ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["BaudRate"],
                                           StopBit = ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["StopBit"],
                                           Parity = ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Parity"],
                                           ByteSize=ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["ByteSize"])

            #################Wait for Binh san from PyInstruct write Ladder program for PLC push data actively###########################                
                
                try: #if sucessfully connected
                    MemValue.set(PLC_Serial.ReadAddr(ReadAddress = Mem.get(),
                                                        Slave=ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["SlaveID"]))
                    Status.set("Status: Read Sucessfully !")
                except Exception as e: #inform error if connection ran into problem!
                    Status.set("Status: Failed to connnect. Check again Serial Configuration")        
                    print(e)
            
            
            #Setup Test Serial Connection Button
            B_TestConn = Button(master=LF_Configuration, text="Test",command= lambda: Test_Connection(100000), width=10)
            B_TestConn.place(x=30, y=165)

            #Save Serial Connection Function
            def Save_Connection():
                ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Port"] = Port.get()
                ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["BaudRate"] = BaudRate.get()
                ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["StopBit"] = StopBit.get()
                ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Parity"] = Parity.get()
                ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["ByteSize"] = ByteSize.get()
                ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["SlaveID"] = SlaveID.get()
                ConfigValues["Config"]["ConnMethod_Config"]["Serial"]["Register"] = Mem.get()
                ConfigValues["Config"]["ConnMethod_Active"]["LAN"] = 0
                ConfigValues["Config"]["ConnMethod_Active"]["Serial"] = 1
                #Write the setup
                with open(ConfigFilePath, 'w') as f:
                    json.dump(ConfigValues, f)
                    f.close()
                    Status.set("Status: Saved Sucessfully!")

            #Setup Save Serial Connection Button
            B_SaveConn = Button(master=LF_Configuration, text="Save",command=Save_Connection, width=10)
            B_SaveConn.place(x=150, y=165)

        r = IntVar()
        if ConfigValues["Config"]["ConnMethod_Active"]["LAN"] == 1:
            r.set(0)
            LAN_Setup()
        elif ConfigValues["Config"]["ConnMethod_Active"]["Serial"] == 1:
            r.set(1)
            Serial_Setup()
        else:
            r.set(100)

        RB_LAN = Radiobutton(master=LeftFrame, 
                             text="LAN",
                             variable=r, 
                             value=0, 
                             command=LAN_Setup)
        RB_LAN.place(x=10, y=25)
        RB_Serial = Radiobutton(master=LeftFrame, 
                                text="SERIAL",
                                variable=r, 
                                value=1, 
                                command=Serial_Setup)
        RB_Serial.place(x=10, y=45)

        Conn_SettingWindow.mainloop()        
    
    def PDF(self, geometry = "450x100+50+50"):

        #For Debuging
        if MainWindow.DEBUG == True:
            print("======PDF Location Setting Windows======")
        
        PDF_SettingWindow = Toplevel()
        #init Status variable
        Status = StringVar()

        #open Config File
        try:
            f = open(ConfigFilePath)
            ConfigValues = json.load(f)
            f.close()
            Status.set("Status: ")
        except:
            Status.set("Status: Cannot open Json setup file")

        PDF_SettingWindow.geometry(geometry)
        PDF_SettingWindow.resizable(width=False, height=False)
        PDF_SettingWindow.update_idletasks()
        PDF_SettingWindow.title("PDF Location Setting")
        
        #For Debuging
        if MainWindow.DEBUG == True:
            print(f"ConfigValues: \n{ConfigValues['Config']['PDF_File']}\n")  
        
        #init variables
        PDFLocation = StringVar()
        PDFLocation.set(ConfigValues['Config']['PDF_File']['Location'])

        #Pdf setup location Label and Entry
        def PDFBrowse():
            PDFFilePath = filedialog.askopenfile(mode='r',initialdir='/',
                                                 filetypes=(("PDF file","*.pdf"),("all file","*.*")),
                                                 title="Select Instruction PDF File").name
            if PDFFilePath == PDFLocation.get():
                Status.set("Status: Nothing's changed")
            else:
                PDFLocation.set(PDFFilePath)
                Status.set("Status: PDF Location has changed !")

        B_PDFBrowsing = Button(master=PDF_SettingWindow, 
                               text="Browse PDF", 
                               command=PDFBrowse)
        B_PDFBrowsing.place(x=10, y =13)
        E_PDFLocation = Entry(master=PDF_SettingWindow, 
                              textvariable=PDFLocation, 
                              font=("Segoe 12"), width=32)
        E_PDFLocation.place(x=120, y=15)

        #Setup Save Configuration button.
        def Save_PDFLocation():
            ConfigValues['Config']['PDF_File']['Location'] = PDFLocation.get()
            with open(ConfigFilePath, "W") as f:
                json.dump(ConfigValues, f)
                f.close()
            Status.set("Status: Saved Sucessfully!")
        B_Save = Button(master=PDF_SettingWindow, 
                        text="Save", 
                        command=Save_PDFLocation, 
                        font=("Segoe 10"), width=9)
        B_Save.place(x=200, y=45)

        # Setup Status Bar
        L_Status = Label(master=PDF_SettingWindow, 
                         textvariable=Status, 
                         relief=SUNKEN, anchor="w", 
                         state="disabled", bd=1)
        L_Status.place(x=0, y = PDF_SettingWindow.winfo_height()-20,relwidth=True)
        PDF_SettingWindow.mainloop()

    def About(self, geometry="200x100+50+50"):
        
        # For Debuging
        if MainWindow.DEBUG == True:
            print("======About Windows======")
            print(f"PyInstructt Version: {MainWindow.Version}")

        About = Toplevel()
        About.geometry(geometry)
        About.resizable(width=False, height=False)
        self.frame = Frame(About)
        self.label = Label(master=About, text=f"PyInstructt Version: {MainWindow.Version}")
        self.label.pack()
        self.frame.mainloop()