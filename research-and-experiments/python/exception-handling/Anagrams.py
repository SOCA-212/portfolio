
s1 = input('S1: ')
s2 = input('S2: ')

s1 = s1.replace(' ', '')
s2 = s2.replace(' ', '')

s1 = s1.lower()
s2 = s2.lower()

f = False

if len(s1) == len(s2):
    for x in s1:
        if s2.find(x) != -1:
            s2 = s2.replace(x, '', 1)
            f = True
        else:
            f = False
            break
    if f:
        print('Anagrams')
    else:
        print('Not Anagrams')
else:
    print('Not Anagrams')
