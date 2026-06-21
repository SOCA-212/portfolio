# USAGE
# python pan_tilt_tracking.py --cascade haarcascade_frontalface_default.xml

# import necessary packages
from multiprocessing import Manager
from multiprocessing import Process
from imutils.video import VideoStream
from privatelib.objcenter import ObjCenter
from privatelib.pid import PID
#import pantilthat as pth
import argparse
import signal
import time
import sys
import cv2
from imutils.video import FPS

########################################
import RPi.GPIO as GPIO

panPin = 8
tltPin = 11
timesleep = 0.03

GPIO.setmode(GPIO.BOARD)
GPIO.setwarnings(False)
GPIO.setup(panPin,GPIO.OUT)
GPIO.setup(tltPin,GPIO.OUT)

panServo = GPIO.PWM(panPin,50)
tltServo = GPIO.PWM(tltPin,50)

########################################
# define the range for the motors
servoRange = (-90, 90)

# function to handle keyboard interrupt
def signal_handler(sig, frame):
	# print a status message
	print("[INFO] You pressed `ctrl + c`! Exiting...")

	# disable the servos
	# disable the servos
	#pth.servo_enable(1, False)
	########################################

	#panServo.stop()
	#tltServo.stop()

	########################################

	# exit
	sys.exit()

def obj_center(args, objX, objY, centerX, centerY):
	# signal trap to handle keyboard interrupt
	signal.signal(signal.SIGINT, signal_handler)

	# start the video stream and wait for the camera to warm up
	vs = VideoStream(usePiCamera=True).start()
	time.sleep(2.0)

	# initialize the object center finder
	obj = ObjCenter(args["cascade"])
	lastWindow = None
	temp = 0
	fps = FPS().start()

	# loop indefinitely
	while True:
		# grab the frame from the threaded video stream and flip it
		# vertically (since our camera was upside down)
		frame = vs.read()
		frame = cv2.flip(frame, 1)
		
		# calculate the center of the frame as this is where we will
		# try to keep the object
		(H, W) = frame.shape[:2]
		centerX.value = W // 2
		centerY.value = H // 2
		frameCenter = (centerX.value, centerY.value)
		#print (W, H)
		# find the object's location
		if temp == 50:
			temp = 0
			lastWindow = None
		objectLoc = obj.update(frame, frameCenter, lastWindow)
		((objX.value, objY.value), rect, lastWindow) = objectLoc
		# extract the bounding box and draw it
		if rect is not None:
			(x, y, w, h) = rect
			cv2.rectangle(frame, (x, y), (x + w, y + h), (0, 255, 0),
				2)
			temp = temp + 1

		# display the frame to the screen
		cv2.imshow("Pan-Tilt Face Tracking", frame)
		cv2.waitKey(1)
		fps.update()
		fps.stop()
		print("[INFO] approx. FPS: {:.2f}".format(fps.fps()))
	

def pid_process(output, p, i, d, objCoord, centerCoord):
	# signal trap to handle keyboard interrupt
	signal.signal(signal.SIGINT, signal_handler)

	# create a PID and initialize it
	p = PID(p.value, i.value, d.value)
	p.initialize()

	# loop indefinitely
	while True:
		# calculate the error
		error = centerCoord.value - objCoord.value

		# update the value
		output.value = p.update(error)

def in_range(val, start, end):
	# determine the input vale is in the supplied range
	return (val >= start and val <= end)

def set_servos(pan, tlt):
	# signal trap to handle keyboard interrupt
	signal.signal(signal.SIGINT, signal_handler)
	
	last1 = 0.
	last2 = 0.

	# loop indefinitely
	while True:
		# the pan and tilt angles are reversed
		panAngle = -1 * pan.value
		tltAngle = -1 * tlt.value
		

		# if the pan angle is within the range, pan
		if (in_range(panAngle, servoRange[0], servoRange[1])):
			#pth.pan(panAngle)
			panServo.start(0)
			########################################
			dutyCycle1 = (panAngle + 90) / 18. + 2.
			r1 = last1 / dutyCycle1 
			#print (r1)
			if (r1 > 1.05) or (r1 < 0.95):
				panServo.ChangeDutyCycle(dutyCycle1) 
				last1 = dutyCycle1
				#print (dutyCycle1)
				time.sleep(timesleep)
			
			########################################

		# if the tilt angle is within the range, tilt
		if in_range(tltAngle, servoRange[0], servoRange[1]):
			#pth.tilt(tltAngle)
			tltServo.start(0)
			########################################
			dutyCycle2 = (tltAngle + 90) / 18. + 2.
			r2 = last2 / dutyCycle2 
			#print (r2)
			if (r2 > 1.05) or (r2 < 0.95):
				tltServo.ChangeDutyCycle(dutyCycle2) 
				last2 = dutyCycle2
				#print (dutyCycle1)
				time.sleep(timesleep)
			
			########################################
			


# check to see if this is the main body of execution
if __name__ == "__main__":
	# construct the argument parser and parse the arguments
	ap = argparse.ArgumentParser()
	ap.add_argument("-c", "--cascade", type=str, required=True,
		help="path to input Haar cascade for face detection")
	args = vars(ap.parse_args())

	# start a manager for managing process-safe variables
	with Manager() as manager:
		# enable the servos
		

		# set integer values for the object center (x, y)-coordinates
		centerX = manager.Value("i", 0)
		centerY = manager.Value("i", 0)

		# set integer values for the object's (x, y)-coordinates
		objX = manager.Value("i", 0)
		objY = manager.Value("i", 0)

		# pan and tilt values will be managed by independed PIDs
		pan = manager.Value("i", 0)
		tlt = manager.Value("i", 0)

		# set PID values for panning
		panP = manager.Value("f", 0.11)
		panI = manager.Value("f", 0.10)
		panD = manager.Value("f", 0.002)

		# set PID values for tilting
		tiltP = manager.Value("f", 0.11)
		tiltI = manager.Value("f", 0.10)
		tiltD = manager.Value("f", 0.002)

		# we have 4 independent processes
		# 1. objectCenter  - finds/localizes the object
		# 2. panning       - PID control loop determines panning angle
		# 3. tilting       - PID control loop determines tilting angle
		# 4. setServos     - drives the servos to proper angles based
		#                    on PID feedback to keep object in center
		processObjectCenter = Process(target=obj_center,
			args=(args, objX, objY, centerX, centerY))
		processPanning = Process(target=pid_process,
			args=(pan, panP, panI, panD, objX, centerX))
		processTilting = Process(target=pid_process,
			args=(tlt, tiltP, tiltI, tiltD, objY, centerY))
		processSetServos = Process(target=set_servos, args=(pan, tlt))

		# start all 4 processes
		processObjectCenter.start()
		processPanning.start()
		processTilting.start()
		processSetServos.start()

		# join all 4 processes
		processObjectCenter.join()
		processPanning.join()
		processTilting.join()
		processSetServos.join()

		# disable the servos
		########################################

		#panServo.stop()
		#tltServo.stop()

		########################################
