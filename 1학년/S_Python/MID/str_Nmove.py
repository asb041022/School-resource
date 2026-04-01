'''
1. str 변수의 문자값을 하나씩 읽어 순방향, 역방향으로 출력
2. 역삼각형, 삼각형 모양 출력
3. 좌에서 우로 흐르도록 코드 수정
'''
#1. 하나씩 읽어 순방향, 역방향 출력
str = "Python Programming"
s_list = list(str)
rv_str = list(reversed(s_list))
slen = len(str)

print(''.join(s_list))
print(''.join(rv_str))


#2. 역삼각형, 삼각형 모양 출력
for i in range(slen):
    for j in range(i, slen):
        print("%c" %str[j], end='')
    print()
print()

for i in range(slen):
    for j in range(slen-i-1, slen):
        print("%c" %str[j], end='')
    print()
print()