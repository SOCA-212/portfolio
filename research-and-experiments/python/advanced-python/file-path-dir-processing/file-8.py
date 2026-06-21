from os import strerror

counters = {chr(ch): 0 for ch in range(ord('z'), ord('a') - 1,  -1)}
file_name = input("Enter the name of the file to analyze: ")
try:
    file = open(file_name, "rt")
    for line in file:
        for char in line:
            if char.isalpha():
                counters[char.lower()] += 1
    file.close()
    file = open(file_name + '.hist', 'wt')
    # Note: we've used a lambda to access the directory's elements and set reverse to get a valid order.
    for char in sorted(counters.keys(), key=lambda x: counters[x], reverse=True):
        c = counters[char]
        if c > 0:
            file.write(char + ' -> ' + str(c) + '\n')
    file.close()
except IOError as e:
    print("I/O error occurred: ", strerror(e.errno))

words = ['cat', 'dog', 'elephant', 'ant']
sorted_words = sorted(words, key=len, reverse=True)
print(sorted_words)  # Output: ['cat', 'dog', 'ant', 'elephant']
