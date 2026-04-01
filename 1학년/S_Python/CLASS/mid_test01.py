goal = int(input())
sum = 0
n = 0

while goal > sum:
    n += 1
    sum += n
print("1~%d의 합: %d" %(n,sum))
