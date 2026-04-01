col = int(input("열 수: "))

for s in range(2, 9+1, col): #각 단 행의 시작 단 값 제어
    for i in range(1, 9+1): #곱 수 (1~9)
        for dan in range(s, s+col): #단 반복
            if dan <= 9:
                print("%dx%d=%2d \t" %(dan, i, dan*i), end='')
        print()