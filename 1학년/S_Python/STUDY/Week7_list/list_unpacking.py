alist = [[0, 3, 2], [6, 1, 0], [8, 3, 6], [6, 9, 7]]

for c1, c2, c3 in alist: #리스트 언팩킹
    print(c1, c2, c3)

alist = [[0, 3, 2], [6, 1, 0], [8, 3, 6], [6, 9, 7]]

for x in alist:
    c1, c2, c3 = x #리스트 언팩킹
    print(c1, c2, c3)
