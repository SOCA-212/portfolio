from datetime import datetime, timezone

my_dt = datetime(year=2020, month=11, day=4, hour=14, minute=53, second=0)

print(my_dt.strftime('%Y/%m/%d %H:%M:%S'))
print(my_dt.strftime('%y/%B/%d %H:%M:%S %p'))
print(my_dt.strftime('%a, %Y %b %d'))
print(my_dt.strftime('%A, %Y %B %d'))
print(my_dt.strftime('Weekday: %w'))
print(my_dt.strftime('Day of the year: %j'))
print(my_dt.strftime('Week number of the year: %U'))