'''
랜덤한 3자리 숫자 맞추기 게임을 완성하시오.

랜덤한 3자리 정수(1~999) 발생, 단 각 자리 수의 값은 같으면 안됨
게이머는 추측하는 3자리 값을 키보드로 입력 (맞출 떄까지)
각 위치(digit)에서 값이 같으면 Strike, 값은 존재하나 위치가 다르면 Ball로 처리
매회 “>>%d Strike, %d Ball”로 결과 제공
게임 종료 조건 : 3 Strike 또는 입력 값 00
'''

import random

#랜덤 숫자를 뽑아볼건데
def generate_random_number():
    while True:
        num = random.randint(100, 999) #3자리면 100부터 카운트 해야하려나?
        digits = set(str(num))
        if len(digits) == 3:
            return num

def check_guess(guess, target):
    strike = 0
    ball = 0
    for i in range(3):
        if guess[i] == target[i]:
            strike += 1
        elif guess[i] in target:
            ball += 1
    return strike, ball

target = generate_random_number()
# print("3자리 수는?")

while True:
    guess_str = input("3자리 수는?")
    if guess_str == "00":
        print(f"정답은 {target}")
        break
    guess = [int(c) for c in guess_str]
    if len(guess) != 3 or len(set(guess)) != 3:
        print("땡 다시!!")
        continue
    strike, ball = check_guess(guess, str(target))
    print(f">>{strike} Strike, {ball} Ball")
    if strike == 3:
        print("이겼습니당!")
        break
