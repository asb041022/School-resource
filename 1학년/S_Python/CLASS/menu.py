
## [실습] 카페 메뉴표를 딕셔너리로 구성하기 (소분류 메뉴표 생성)
#(소분류) 메뉴표 만들기
menu = {'COFFEE': [['에스프레소', 3.0], ['아메리카노', 3.0], ['카페라떼', 4.0], ['카프치노', 4.0]],
          'LATTE': [['말차라떼', 4.0], ['초코라떼', 4.0], ['카페라떼', 4.0]],
          'TEA': [['청귤차', 4.0], ['자몽차', 4.0], ['레몬차', 4.0], ['카모마일', 4.5]],
          'ADE': [['자몽에이드', 4.5], ['레몬에이드', 4.5], ['청포도에이드', 4.5]],
          'JUICE': [['망고', 4.5], ['바나나', 4.5], ['딸기', 4.5], ['키위', 4.5]],
          'SMOOTHIE': [['청귤스무디', 4.5], ['요거트스무디', 4.5]],
          'MILK TEA': [['흑당밀크티', 4.5], ['달고나밀크티', 4.5]]}

# for title, mlist in menu.items():
#     print(title, " : ", mlist)

menugroup = {}
no = 0
selmlist = [] #장바구니

for title in menu.keys():
    menugroup[no] = title
    no += 1
while True:   
    print("[[대분류 메뉴 번호 선택]]")
    for no, title in menugroup.items():
        print('[%d]' %no, title)
    nogroup = -1
    while nogroup < 0 or nogroup >= len(menugroup):
        nogroup = int(input(">>메뉴 그룹 (번호) 선택: "))
    inkey = menugroup.get(nogroup)
    mlist = menu.get(inkey)
    print("===<< 소분류 메뉴 선택 >>===")
    seq= 0
    for menu, price in mlist:
        price("[%d] %s %4.1f" %(seq, menu, price))
        seq += 1
    nomenu = int(input(">>메뉴(번호) 선택: "))
    print(mlist[nomenu][0])
    while inqty < 0:
        inqty = int(input(">>몇잔을 원하십니까? "))
        if inqty > 0:
            totprice = mlist[nomenu][1] * inqty * 1000
            slist = [mlist[nomenu][0], mlist[nomenu][1], inqty, totprice]
            selmlist.append(slist)
    insel = input(">>계속 주문을 하시겠습니까? [종료 : x, 계속: Enter] ").lower()
    if insel == 'x':
        break
print("===<< 주문 결과 >>===")
totqty = totwon = 0
for menu, price, qty, tot in selmlist:
    price(menu, price, qty, won)
print('-'*40)
print(totqty, totwon)