user_in = input("숫자를 입력하세요: ")

if user_in.isdigit():
    user_in = int(user_in)

    num = 1
    for i in range(1, user_in + 1):
        for j in range(i):
            print(num, end=' ')
            num += 1
        print()
else:
    print("유효한 숫자를 입력하세요.")