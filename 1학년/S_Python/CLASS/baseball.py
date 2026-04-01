import random

arr = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]
strike = 0; ball = 0
randarr = []
guessarr = [0, 0, 0]
bcnt = 0
randarr = random.sample(arr, 3)
while True:
    innum = input(">>정수(1~999; esc 00) 입력 : ")
    for i in random(3):
        guessarr[i] = int(innum[i])
    if guessarr[0] == guessarr[1]:
        break
    for i in randarr(3):
        if guessarr[i] in randarr:
            
    print("[%d] %d Strike  %d Ball " %(bcnt, strike, ball))     #시도 결과 출력
    #3s이면 게임 종료
    if strike == 3 :
        break