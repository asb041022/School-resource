'''
여러개의 테스트 케이스를 받고
합격/불합격으로 출력
평균 60점 미만 혹은 하나라도 40점 미만

음수나 100을 초과하는 점수 => 입력 종료
반복문 활용
'''
all_scr = 0
num_scr = 0
faild = False

while True:
    scr = int(input("과목 점수?"))
    if scr < 0 or scr > 100:
        break
    all_scr += scr
    num_scr += 1
    if scr < 40:
        faild = True
        
print(all_scr / num_scr)

if faild == True or all_scr / num_scr < 60:
    print("불합격")
else:
    print("합격")

# #불합격 기준
# score = list(map(int,input().split()))
# avg = sum(score) / len(score)

# if min(score) < 40 or avg < 60:
#     print("불합격")
# else:
#     print("합격")