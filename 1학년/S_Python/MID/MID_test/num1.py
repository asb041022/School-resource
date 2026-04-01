'''
입력받은 성별에 따라 남탕 여장 입장 출력
5세 이하 => 아무탕이나 입장! 출력
그외 => 잘못된 입력!!
'''
gender = input("성별은(남자: m, 여자: w)?)")
age = int(input("연령은? "))

if age > 5:
    if gender == "m":
        print("남탕으로 입장!")
    else:
        print("여탕으로 입장!")
elif 0 <= age <= 5:
    print("아무탕이나 입장!")
else:
    print("!!잘못된 입력!!")