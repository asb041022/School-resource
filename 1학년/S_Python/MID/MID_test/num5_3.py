import calendar


##[함수] 년,월을 받아 월의 마지막 일자 반환
def get_month_end(y, m):
    val = calendar.monthrange(y, m)
    return val[1]


##[함수] 년,월을 받아 1일의 요일 순서번호 반환(0이 월)
def get_month_weekday(y, m):
    val = calendar.monthrange(y, m)
    return val[0]


##[Main]
year = int(input("년도(4자리): "))
for month in range(1, 13):
    wday = get_month_weekday(year, month)  # 해당 년도/달의 1일의 요일 순서 값
    mend = get_month_end(year, month)  # 해당 년도/달의 마지막 날의 값

    print(f"{month}월".center(20))
    print("일 월 화 수 목 금 토")

    for d in range(1, mend + 1):
        print(f"{d:2d} ", end="")
        # 일요일인 경우 줄바꿈
        if (d + wday) % 7 == 0:
            print()
        # 마지막 날짜가 토요일이 아닌 경우, 남은 공백 출력
        elif d == mend and (d + wday) % 7 != 0:
            for i in range(7 - (d + wday) % 7):
                print("   ", end="")
    print("\n")
