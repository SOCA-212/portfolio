from LABPoint import Point
import math

class Triangle(Point):
    def __init__(self, p1, p2, p3):
        self.__p1 = p1
        self.__p2 = p2
        self.__p3 = p3
    def perimeter(self):
        self.__c12 = self.__p1.distance_from_point(self.__p2)
        self.__c13 = self.__p1.distance_from_point(self.__p3)
        self.__c23 = self.__p2.distance_from_point(self.__p3)
        return self.__c12 + self.__c13 + self.__c23
    
triangle = Triangle(Point(0, 0), Point(1, 0), Point(0, 1))
print(triangle.perimeter())