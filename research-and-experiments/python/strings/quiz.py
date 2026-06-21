class I:
    # count = 0
    def __init__(self):
        self.s = 'abc'
        self.i = 0
        self.count = 0

    def __iter__(self):
        return self

    def __next__(self):
        # try:
        if self.i == len(self.s):
            raise StopIteration
        v = self.s[self.i]
        self.i += 1
        return self.s
        # except StopIteration:
        #     I.count += 1
        #     print(I.count, ' finished iteract ')
        #     self.i = 0
        #     return None
# i = I()
# print(dir(i))
o = I()
for x in o:
    print(x, 'here it is')
print(I())

