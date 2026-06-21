from zebra import Zebra

# Create a Zebra object (replace 'my_printer' with the name of your printer)
z = Zebra('my_printer')

# Get a list of available printer queues
queues = z.getqueues()
print(queues)

# Set the printer queue (replace 'my_queue' with the name of your queue)
z.setqueue('my_queue')

# Set up the label printer using EPL2
# (replace the parameters with your specific settings)
z.setup(direct_thermal=True, label_height=(320, 32), label_width=608)

# Send raw commands to the printer
# (replace 'my_commands' with your specific commands)
z.output('my_commands')
