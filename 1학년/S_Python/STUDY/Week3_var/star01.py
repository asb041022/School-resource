n = int(input("층 수(0~100): "))
for i in range(1, n+1, 1):
    print(" " * (n-i) + "*" * i)