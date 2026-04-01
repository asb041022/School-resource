'''
5개를 입력받고
합격/불합격으로 출력
평균 60점 미만 혹은 하나라도 40점 미만

if문 활용
'''
#합격 기준
score = list(map(int,input().split()))
avg = sum(score) / len(score)

print(avg)

if min(score) >= 40 and avg >= 60 :
    print("합격")
else:
    print("불합격")


# #불합격 기준
# score = list(map(int,input().split()))
# avg = sum(score) / len(score)

# if min(score) < 40 or avg < 60:
#     print("불합격")
# else:
#     print("합격")

'''
리스트는 단순히 score < 40 과 같은 모양으로 비교할 수 없음
점수중 하나라도 40점 미만이면 불합격 = 최소 점수가 40점 미만이면 불합격
=> list중 가장 작은값으로 비교해 판단하면 되는일
'''