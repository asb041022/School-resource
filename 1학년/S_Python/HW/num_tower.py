n = int(input("몇층? : "))

current_num = 1
for i in range(1, n + 1):
    row = ""
    for j in range(i):
        row += str(current_num) + " "
        current_num += 1
    print(row)

#0번 시안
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


#1번 시안
def build_pyramid(n):
    current_number = 1
    row = 1
    
    while current_number <= n:
        for i in range(row):
            if current_number > n:
                break
            print(current_number, end=' ')
            current_number += 1
        print()
        row += 1

try:
    user_input = int(input("숫자를 입력하세요: "))
    build_pyramid(user_input)
except ValueError:
    print("유효한 숫자를 입력하세요.")

#2번 시안
user_in = input("숫자를 입력하세요: ")

if user_in.isdigit():
    user_in = int(user_in)
    c_num = 1
    row = 1

    while c_num <= user_in:
        for i in range(row):
            if c_num > user_in:
                break
            print(c_num, end=' ')
            c_num += 1
        print()
        row += 1
else:
    print("유효한 숫자를 입력하세요.")

#3번 시안 (for문 두개)
try:
    user_in = int(input("숫자를 입력하세요: "))
    c_num = 1

    for i in range(1, user_in + 1):
        for j in range(i):
            if c_num > user_in:
                break
            print(c_num, end=' ')
            c_num += 1
        print()
except ValueError:
    print("유효한 숫자를 입력하세요.")
    
#4번 시안
user_in = input("숫자를 입력하세요: ")

if user_in.isdigit():
    user_in = int(user_in)
    c_num = 1

    for i in range(1, user_in + 1):
        for j in range(i):
            if c_num > user_in:
                break
            print(c_num, end=' ')
            c_num += 1
        print()
else:
    print("유효한 숫자를 입력하세요.")

#4번 함수처리
def build_pyramid(n):
    c_num = 1

    for i in range(1, n + 1):
        for j in range(i):
            if c_num > n:
                break
            print(c_num, end=' ')
            c_num += 1
        print()

def main():
    user_in = input("숫자를 입력하세요: ")

    if user_in.isdigit():
        user_in = int(user_in)
        build_pyramid(user_in)
    else:
        print("유효한 숫자를 입력하세요.")

if __name__ == "__main__":
    main()
