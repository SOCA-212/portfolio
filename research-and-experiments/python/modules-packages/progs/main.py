from sys import path

path.append('C:\\Users\\v2122\\Desktop\\Project\\PCAP\\M1\\modules')
path.append('C:\\Users\\v2122\\Desktop\\Project\\PCAP\\M1\\packages\\extrapack.zip')

import module
# import extra



import extra.good.best.sigma as sig
import extra.good.alpha as alp
from extra.iota import FunI
from extra.good.beta import FunB

print(sig.FunS())
print(alp.FunA())
print(FunI())
print(FunB())



# # print(module.__counter)

# zeroes = [0 for i in range(5)]
# ones = [1 for i in range(5)]
# print(module.suml(zeroes))
# print(module.prodl(ones))

# for i in path:
#     print(i)