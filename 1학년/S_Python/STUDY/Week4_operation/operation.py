#산술 연산자
x = int(input("나눠지는 수: "))
y = int(input("나누는 수: "))

print("%d를 %d로 나눈 몫 = %d" %(x, y, x//y))
print("%d를 %d로 나눈 몫 = %d" %(x, y, x%y))

#비교 연산자
age = int(input("나이를 입력하세요: "))
print("매표 가능 여부: ", age >= 17)

#논리 연산자
score = float(input("점수 입력: "))
absence = int(input("결석 횟수 입력: "))
print("F학점 여부 = ", (score < 60) or (absence >= 4))

#대입 연산자
x = 10
y = 5
x += y
x *= y
x %= y