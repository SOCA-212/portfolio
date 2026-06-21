while True:
    try:
        obj = input('object: ')
        inv = input('invironment: ')

        obj = obj.replace(' ', '').lower()
        inv = inv.replace(' ', '').lower()
        x = 0
        r = False
        for ch in obj:
            while x < len(inv):
                if inv.find(ch, x) != -1:
                    i = inv.find(ch, x)
                    x = i + 1
                    r = True
                else:
                    r = False
                    print('not exist')
                break
            if r == False:
                break
            else:
                continue
        if r == True:
            print('exist')
    except:
        pass