s = 'In the hole in the ground there lived a hobbit'
first_index = s.find('h')
second_index = s.rfind('h')
print(s[:first_index+1] + s[first_index+1:second_index].replace('h', 'H') + s[second_index:])