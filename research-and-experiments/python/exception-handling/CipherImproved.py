i = input("string: ")
s = int(input("Step: "))
o = ""
for char in i:
    if char.isalpha() != True:
        o = o + char
    elif char.isupper() == True:
        neworder = ord(char) + s
        if neworder > ord("Z"):
            neworder = ord(char) + s - (ord('Z') - ord('A') + 1) 
        o = o + chr(neworder)
    else:
        neworder = ord(char) + s
        if neworder > ord("z"):
            neworder = ord(char) + s - (ord('z') - ord('a') + 1)
        o = o + chr(neworder)
print(o)
