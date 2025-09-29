s = 'comfort'
first_result = s.find('f')
if first_result == -1:
    pass
last_result = s.rfind('f')
if first_result == last_result:
    print(first_result)
else: 
    print(first_result, last_result)
    
a = 'office'
first_result = a.find('f')
if first_result == -1:
    pass
last_result = a.rfind('f')
if first_result == last_result:
    print(first_result)
else: 
    print(first_result, last_result)
    