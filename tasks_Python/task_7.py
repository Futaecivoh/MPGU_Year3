s = 'In the hole in the ground there lived a hobbit'
first_index = s.find('h')
second_index = s.rfind('h')
print(s[:first_index] + s[second_index + 1:])