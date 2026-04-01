#1차
'''
scr1 = int(input("점수 : "))
scr2 = int(input("점수 : "))
scr3 = int(input("점수 : "))
scr4 = int(input("점수 : "))
scr5= int(input("점수 : "))

if scr1 <40 or scr2<40 or scr3<40 or scr4< scr5<40:
    print("불합격")
elif (scr1+scr2+scr3+scr4+scr5)//5 < 60:
    print("불합격")
else:
    print("합격")
'''  
#2차
'''
scr1 = int(input("점수 : "))
scr2 = int(input("점수 : "))
scr3 = int(input("점수 : "))
scr4 = int(input("점수 : "))
scr5= int(input("점수 : "))
result = "합격"

#과목당 판정
if scr1 < 40 or scr2 < 40 or scr3 < 40 or scr4 < 40 or scr5 < 40:
    result = "불합격"
#평균 판정
if (scr1+scr2+scr3+scr4+scr5)//5 < 60:
    result = "불합격"

print(result)
if문이 or 로 연결됨 => 점수가 40이거나 평균 60 아래
'''
#3차
'''
scr1 = int(input("점수 : "))
scr2 = int(input("점수 : "))
scr3 = int(input("점수 : "))
scr4 = int(input("점수 : "))
scr5= int(input("점수 : "))
result = "불합격"

#과목당 판정
if scr1 >= 40 and scr2 >= 40 and scr3 >= 40 and scr4 >= 40 and scr5 >= 40:
    result = "합격"
#평균 판정
elif (scr1+scr2+scr3+scr4+scr5)//5 >= 60:
    result = "합격"

print(result)
'''
#4차
'''
scr1 = int(input("점수 : "))
scr2 = int(input("점수 : "))
scr3 = int(input("점수 : "))
scr4 = int(input("점수 : "))
scr5= int(input("점수 : "))
result = "불합격"

#과목당 판정
if scr1 >= 40 and scr2 >= 40 and scr3 >= 40 and scr4 >= 40 and scr5 >= 40:
    sum = (scr1+scr2+scr3+scr4+scr5)
    if sum//5 >= 60:
        result = "합격"

print(result)
'''
#5차
'''
result = "불합격"
for i in range(1, 5+1):
    scr = int(input("[%d]점수 : " %i))
if scr1 >= 40 and scr2 >= 40 and scr3 >= 40 and scr4 >= 40 and scr5 >= 40:
    sum = (scr1+scr2+scr3+scr4+scr5)
    if sum//5 >= 60:
        result = "합격"
'''
'''
result = "합격"
sum = 0
n = 0

while True:
    scr = int(input("[%d]점수 : " %i))
    if scr < 0 or scr > 100:
        break
    if scr < 40:
        sum += scr
        if sum/n < 60:
            result = "불합격"
'''
'''

'''
'''
scr = list(map(int, input().split()))

for i in scr:
    if i < 40:
        print("None Pass")
    elif sum(scr)/len(scr) < 60:
        print("None Pass")
    else:
        print("Pass")
'''

scr = list(map(int, input().split()))

avg_score = sum(scr) / len(scr)

if avg_score >= 60 and all(s >= 40 for s in scr):
    print("Pass")
else:
    print("None Pass")
