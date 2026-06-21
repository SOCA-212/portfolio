class Timer:
    def __init__(self, h = 0, m = 0, s = 0):
        self.__h = h
        self.__m = m
        self.__s = s

    def __str__(self):
        if self.__s < 10:
            self.__str_s = '0' + str(self.__s)
        else: self.__str_s = str(self.__s)
        if self.__m < 10:
            self.__str_m = '0' + str(self.__m)
        else: self.__str_m = str(self.__m)
        if self.__h < 10:
            self.__str_h = '0' + str(self.__h)
        else: self.__str_h = str(self.__h)
        return self.__str_h + ':' + self.__str_m + ':' + self.__str_s

    def next_second(self):
        self.__s += 1
        if self.__s == 60:
            self.__s = 0
            self.__m += 1
            if self.__m == 60:
                self.__m = 0
                self.__h += 1
                if self.__h == 24:
                    self.__h = 0
    def prev_second(self):
        if self.__s == 0:
            self.__s = 59
            if self.__m == 0:
                self.__m = 59
                if self.__h == 0:
                    self.__h = 23
                else:
                    self.__h -= 1
            else:
                self.__m -= 1
        else:
            self.__s -= 1

# timer = Timer(8, 10, 1)
# print(timer)
# timer.next_second()
# print(timer)
# timer.prev_second()
# print(timer)