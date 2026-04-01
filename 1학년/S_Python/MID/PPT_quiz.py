#2장
'''
print("100")
print(100)

print("%2d" %(123))
print("%04d" %(123))
print("%.1f" %(123.45))
print("%d" %(123.45))

print("%0X" % 30)
print("%x" %(0b10100101))
print("%d" %(0b10100101))
print("%d" %(0xff))

print("나는 '이우주'")
print("나는 \"이우주\"")
print("나는 \\이우주\\")
print("나는 \t이우주")

print(" " * 4, "*" * 1)
print(" " * 3, "*" * 2)
print(" " * 2, "*" * 3)
print(" " * 1, "*" * 4)
print(" " * 0, "*" * 5)
'''

#3장
'''
num = input("0~9 중에 하나만 입력: ")
# print("%d" %num)
print("%c" %num)
print("%d" %int(num))

a = 3
b = 2.0
sum = 5.0
print("%d+%d=%d" %(a,b,sum))
# print("%d + %f = %f" %(a, b, sum))

x = 2
y = 3.1459
answer = x + y

print("%d" %answer)
print("%d" %(x+int(y)))

a = 3
b = 3.0
answer = a <= b
print(answer)
print("%d" % answer)

x = 10
y = 20
temp = y
y = x
x = temp

print("%d" % x)
print("%d" % y)
print("%d" % temp)
'''
#4장
'''
a = 10
b = -12

print(a==b)
print("%s" %(a != b))
print("%d" %(a <= b))

x = 3
y = -3.0

print((x == y) or (abs(x) == abs(y)))
print((x == y) and (abs(x) == abs(y)))
print((x > 0) and (y < 0))

num = 20

num *= 2; print(num)
num //= 2; print(num)
num += 2; print(num)
num %= 10; print(num)
num /= 2; print(num)

kum = 782
won = 0

won = kum // 500
kum %= 500
print(won)
print(kum)

a = 0b11001010
b = 0b10100011

c = a & b; print(bin(c))
c = a | b; print(bin(c))
c = a ^ b
print(bin(c))
c = a & 0x0f
print(bin(c))
c = a ^ 0x0f
print(bin(c))
c = (a << 4) >> 4
print(bin(c))
'''
#6장
'''
for i in range(1, 10, 1):
    cur_n = i
print(cur_n)

for i in range(10):
    cur_n = i
print(cur_n)

for i in range(1, 10, 3):
    cur_n = i
print(cur_n)

for i in range(10, 0, -1):
    cur_n = i
print(cur_n)

sum = 0
seq = 0
while True:
    seq += 1
    if (seq % 2) == 1:
        continue
    else:
        sum += seq
    if sum > 10:
        break
print(seq)
print(sum)

cnt = 0
for i in range(10):
    for j in range(1, 10):
        cnt = cnt + 1
print(cnt)

cnt = 0
for i in range(1, 5):
    for j in range(i, 5):
        cnt += 1
print(cnt) 

for i in range(1, 5):
    for j in range(1, i+1):
        print("%d" %j, end=' ')
print()

for i in range(4, 0, -1):
    for j in range(1, i+1):
        print("%d" %j, end=' ')
print()
'''