'''
숫자로 입력된 금액에 대해 숫자와 한글 형태로 변환해 출력
억단위 이하로 입력된다 가정
맨 끝은 원
9자리 = 억
5자리 = 만
4자리 = 천
3자리 = 백
2자리 = 십
1자리 = x
'''

unit_kum = [100000000, 10000, 1000, 100, 10, 1]  #단위 금액 리스트
unit_won = ['억', '만', '천', '백', '십', '']  #단위 금액 명칭 리스트

#작성할 코드[시작]
inwon = int(input(">금액 입력(천억 단위 이하 숫자로)? "))   #숫자 금액
outwon = ''  #출력될 문자열 초기화

for i in range(len(unit_kum)):
    if inwon >= unit_kum[i]:
        cnt = inwon // unit_kum[i]
        inwon %= unit_kum[i]

        if cnt > 1:
            outwon += str(cnt) + unit_won[i]
        elif cnt == 1:
            outwon += unit_won[i]

    if i == len(unit_kum) - 1 and inwon != 0:
        outwon += str(inwon)

print('>> ' + outwon + '원')
