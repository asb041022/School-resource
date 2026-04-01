import  time

str = "Python Programming"
slen = len(str)
print(slen)

# #문자열 배열로 출력(순방향)
# for i in range(slen):
#     print("%c" %str[i], end='')
# print()

# #문자열 배열로 출력(역방향)
# for i in range(slen-1, 0-1, -1): #slen-1이 포인트
#     print("%c" %str[i], end='')
# print()

# #한문자씩 찍기 (위에서)
# for s in range(0, slen, 1):
#     for i in range(s, slen):
#         print("%c" %str[i], end='')
#     print()

# #한문자씩 찍기 (아래서)
# for s in range(slen, 0-1, -1): 
#     for i in range(s, slen, 1):
#         print("%c" %str[i], end='')
#     print()

# #한문자씩 찍기 (움직임)
# for s in range(0, slen, 1):
#     for i in range(s, slen):
#         print("%c" %str[i], end='')
#         time.sleep(0.25)
#         for i in range(s, slen, 1):
#             print("\b", end='')
            
# #움직이는 전광판
# while True:
#     #한문자씩 찍기 (움직임)
#     for s in range(slen):
#         for i in range(s, slen):
#             print("%c" %str[i], end='')
#         time.sleep(0.25)
#         for i in range(s, slen, 1):
#             print("\b", end='')
                
#     for s in range(slen): 
#         for i in range(slen-s-1, slen):
#             print("%c" %str[i], end='')
#         time.sleep(0.25)
#         for i in range(slen-s-1, slen):
#             print("\b", end='')
while True:
    for i in range(slen):
        for j in range(i, slen):
            print("%c" % str[j], end='')
        time.sleep(0.5)
        for j in range(i, slen):
            print("\b", end='')

    for i in range(slen):
        for j in range(slen-i-1, slen):
            print("%c" %str[j], end='')
        time.sleep(0.5)
        for j in range(slen-i-1, slen):
            print("\b", end='')
print()