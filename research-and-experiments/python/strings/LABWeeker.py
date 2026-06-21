class WeekDayError(Exception):
    pass
	

class Weeker:
    Day_List = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun']

    def __init__(self, day):
        if day in self.Day_List:
            self.__day = day
            self.__ind = self.Day_List.index(day)
        else:
            raise WeekDayError

    def __str__(self):
        return self.__day

    def add_days(self, n):
        self.__ind += n%7
        self.__day = self.Day_List[self.__ind]
    def subtract_days(self, n):
        self.__ind -= n%7
        self.__day = self.Day_List[self.__ind]


# try:
#     weekday = Weeker('Fri')
#     print(weekday)
#     weekday.add_days(15)
#     print(weekday)
#     weekday.subtract_days(23)
#     print(weekday)
#     weekday = Weeker('Monday')
# except WeekDayError:
#     print("Sorry, I can't serve your request.")
    
    