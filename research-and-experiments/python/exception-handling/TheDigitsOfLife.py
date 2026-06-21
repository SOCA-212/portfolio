while True:
    try:
        i = input('input your birth DDMMYYYY: ')
        s = 0
        if i.isdigit():
            for x in i:
                s += int(x)
            while len(str(s)) > 1:
                a = 0
                for x in str(s):
                    a += int(x)
                s = str(a)
            print('result: ', s)
        else:
            raise Exception
    except:
        print('please input valid birth')