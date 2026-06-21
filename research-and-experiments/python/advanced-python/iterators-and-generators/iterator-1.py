class Fib:
    def __init__(self, nn):
        self.__n = nn
        self.__i = 0
        self.__p1 = self.__p2 = 1
        print('init Fib')

    def __iter__(self):
        print("Fib iter")
        return self

    def __next__(self):
        print('next Fib')
        self.__i += 1
        if self.__i > self.__n:
            raise StopIteration
        if self.__i in [1, 2]:
            return 1
        ret = self.__p1 + self.__p2
        self.__p1, self.__p2 = self.__p2, ret
        return ret


class Class:
    def __init__(self, n):
        self.__iter = Fib(n)
        self.__n = n
        print('init')

    def __iter__(self):
        print("Class iter")
        return self.__iter

def my_iter(n):
    for i in range(n):
        yield i + 1

object = Class(8)
print('done p1')
count = 0
for i in object:
    count += 1
    print(i, count)
    