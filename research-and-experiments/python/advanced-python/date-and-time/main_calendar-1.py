import calendar

c = calendar
c.setfirstweekday(firstweekday=6)
c.prcal(2019)
# print('\n')
# for i in c.Calendar().itermonthdays3(2019, 11):
#     print(i, end=' ')
# print('\n')
# print(len(c.Calendar().monthdatescalendar(2019, 11)))
# for i in c.Calendar().monthdays2calendar(2019, 11):
#     print(i)
print(c.SUNDAY)