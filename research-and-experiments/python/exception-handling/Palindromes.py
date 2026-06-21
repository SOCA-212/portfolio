s = input("string: ")
s = s.replace(' ', '')
s = s.upper()
l = len(s)
o = True
for i in range(l):
    if s[i] == s[-i -1]:
        continue
    else:
        o = False
        break
if o == True:
    print('ok')
else:
    print('F')