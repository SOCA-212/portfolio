from calendar import Calendar

class MyCalender(Calendar):
    # def __init__(self):
    #     super().__init__()
    def count_weekday_in_year(self, year, weekday):
        days = 0
        list = []

        for i in range(12):
            for j in self.monthdays2calendar(year, i + 1):
                list.append(j)

        for i in list:
            for j in i:
                if j[0] != 0 and j[1] == weekday:
                    days += 1
        return days

my_cal = MyCalender()
total_days = my_cal.count_weekday_in_year(2019, 0)
print(total_days)
