# L1:
def L1(number):
    s = ""
    if number in [2, 3, 5, 6, 7, 8, 9, 0]:
        s = s + "###"
    elif number == 1:
        s = s + "  #"
    elif number == 4:
        s = s + "# #"
    return s

def L2(number):
    s = ""
    if number in [1, 2, 3, 7]:
        s = s + "  #"
    elif number in [4, 8, 9, 0]:
        s = s + "# #"
    elif number in [5, 6]:
        s = s + "#  "
    return s

def L3(number):
    s = ""
    if number in [2, 3, 4, 5, 6, 8, 9]:
        s = s + "###"
    elif number in [1, 7]:
        s = s + "  #"
    elif number == 0:
        s = s + "# #"
    return s

def L4(number):
    s = ""
    if number in [1, 3, 4, 5, 7, 9]:
        s = s + "  #"
    elif number in [6, 8, 0]:
        s = s + "# #"
    elif number == 2:
        s = s + "#  "
    return s

def L5(number):
    s = ""
    if number in [2, 3, 5, 6, 8, 9, 0]:
        s = s + "###"
    elif number in [1, 4, 7]:
        s = s + "  #"
    return s

for i in range(0, 10):
    print(L1(i), end= " ")
print("\n")
for i in range(0, 10):
    print(L2(i), end= " ")
print("\n")
for i in range(0, 10):
    print(L3(i), end= " ")
print("\n")
for i in range(0, 10):
    print(L4(i), end= " ")
print("\n")
for i in range(0, 10):
    print(L5(i), end= " ")
print("\n")