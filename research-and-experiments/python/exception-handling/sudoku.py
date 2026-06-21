def preCheckInput(s):
    if s.isdigit() and len(s) == 9 and s.find('0') == -1:
        return True
    else:
        return False

def listTo9x9(listOfRows):
    m = [[0 for _ in range(9)] for _ in range(9)]
    for y in range(9):
        for x in range(9):
            m[y][x] = listOfRows[y][x]
    return m

def check9(s):
    ori = '123456789'
    for ch in ori:
        if s.find(ch) != -1 and s.count(ch) == 1:
            return True
        else:
            return False

def checkXy(m):
    for y in range(9):
        sX = ''
        for x in range(9):
            sX += m[y][x]
        if check9(sX) == False:
            return False
    for x in range(9):
        sY = ''
        for y in range(9):
            sY += m[y][x]
        if check9(sY) == False:
            return False
    return True

def check3x3(m):
    for y in range(1, 8, 1):
        for x in range(1, 8 , 1):
            t = m[y-1][x-1] + m[y-1][x] + m[y-1][x+1] + m[y][x-1] + m[y][x] + m[y][x+1] + m[y+1][x-1] + m[y+1][x] + m[y+1][x+1]
            if check9(t) == True:
                return True
            else:
                return False

l = []
for i in range(9):
    ok = False
    while not ok:
        prt = 'number string #' + str(i) + ': '
        temp = input(prt)
        l.append(temp)
        if preCheckInput(l[i]) == False:
            print('please input valid number string')
            ok = False
        else:
            ok = True
m = listTo9x9(l)
if checkXy(m) == True and check3x3(m) == True:
    print('Valid. Done')
else:
    print('Invalid')