goal_m = 100000000 #목표금액 (1억)
m_ci = 0.0025 #이자율 (0.25 = 연단위 0.0025 = 월단위)
svm_month = int(input(">월 적금액(원)? ")) #매월 적금액

sv_m = 0 #현재 적금액
months = 0 #적립 기간(월단위로)
ci = 0 #이번달 이자액


while sv_m < goal_m: #적금액이 목표양보다 커질때까지 반복
    sv_m += svm_month #총 적금액에 추가
    ci = sv_m*m_ci #이자액계산
    sv_m += ci #이자액을 적금액에 추가

    months += 1

years = months // 12
months = months % 12

print(">>%d년 %d개월: %d원" %(years, months, sv_m))