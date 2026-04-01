alist = [[0, 3, 2], [6, 1, 0], [8, 3, 6], [6, 9, 7]]
for x in alist: #x는 리스트
    print(x)

alist = [[0, 3, 2], [6, 1, 0], [8, 3, 6], [6, 9, 7]]
for x in alist:
    for y in x: #x는 리스트, y는 값
        print(y, end=' ')
    print()