#for 반복문을 사용한 리스트 접근 방법

#1
alist = [[0, 3, 2], [6, 1, 0], [8, 3, 6], [6, 9, 7]]

for i in range(len(alist)): #행 접근 = 세로
    for j in range(len(alist[i])): #열 접근 = 가로
        print(alist[i][j], end=' ')
print()

#2
alist = [[0, 3, 2], [6, 1, 0], [8, 3, 6], [6, 9, 7]]

for c1, c2, c3 in alist: #리스트 언팩킹
    print(c1, c2, c3)

#3
alist = [[0, 3, 2], [6, 1, 0], [8, 3, 6], [6, 9, 7]]

for x in alist:
    c1, c2, c3 = x #리스트 언팩킹
    print(c1, c2, c3)