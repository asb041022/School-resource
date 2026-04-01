alist = [[0, 3, 2], [6, 1, 0], [8, 3, 6], [6, 9, 7]]

for i in range(len(alist)):
    print(alist[i])

alist = [[0, 3, 2], [6, 1, 0], [8, 3, 6], [6, 9, 7]]
for i in range(len(alist)): #행 접근
    for j in range(len(alist[i])): #열 접근
        print(alist[i][j], end=' ')
print()