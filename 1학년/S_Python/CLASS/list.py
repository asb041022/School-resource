iscr = [77, 66, 88, 99, 33]

#1. 인덱스로 접근
sum = iscr[0] + iscr[1] + iscr[2] + iscr[3] + iscr[4]
avg = sum / 5

print(sum, avg)

#2. 인덱스에 반복문 직접 접근
sum = 0

for i in range(5):
    sum += iscr[i]
avg = sum / 5

print(sum, avg)

#3. len 함수로 평균 단순화 접근
sum = 0

len_item = len(iscr)
for i in range(len_item): #index 생성
    sum += iscr[i] #index 로 접근

avg = sum / len_item

print(sum, avg)

#4. 반복문에 리스트 직접 접근
sum = 0

len_item = len(iscr)
for x in iscr:
    sum += x

avg = sum / len_item

print(sum, avg)









