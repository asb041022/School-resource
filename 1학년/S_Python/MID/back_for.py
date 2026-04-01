price = int(input('금액 입력:'))
percent = float(input('이율 입력:'))
year = int(input('기간 입력:'))
targetMoney = price
 
for i in range(year):
    targetMoney = targetMoney + targetMoney * percent * 0.01
 
print('-'*30)
print('이율:{}%'.format(percent))
print('원금:{}원'.format(format(price, ',')))
print('{}년 후 금액: {}원'.format(year, format(int(targetMoney), ',')))
 
 
print('-'*30)