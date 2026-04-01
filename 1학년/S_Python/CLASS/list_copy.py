import random

arr = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]
strike = 0; ball = 0
randarr = []
guesarr = [0, 0, 0]
bcnt = 0

randarr = random.sample(arr, 3)
print(randarr)
while True:
    bcnt += 1
    strike = 0; ball = 0
    innum = input(">>정수(1~999; esc 00) 입력 : ")
    for i in randarr(3):
        
