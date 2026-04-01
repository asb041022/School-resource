#내림차순 정렬
list = [30, 10, 20, 50, 40]

def bub_sort(list):
    for i in range (0,len(list)): # 0 1 2 3 ... len
        for j in range(len(list)-1, i , -1): # 4 3 2 1     # 3 2 
            if list[j - 1] < list[j]:                             
                list[j - 1] , list[j] =  list[j] , list[j - 1]
    print(list)
    
bub_sort(list)

#오름차순 정렬
list = [30, 10, 20, 50, 40]

def bub_sort(list):
    for i in range (0,len(list)): # 0 1 2 3 ... len
        for j in range(len(list)-1, i , -1): # 4 3 2 1     # 3 2 
            if list[j - 1] > list[j]:                             
                list[j - 1] , list[j] =  list[j] , list[j - 1]
    print(list)
    
bub_sort(list)
