import os

# 메뉴 사전
menu = {
    '커피': [['에스프레소', 3.0], ['아메리카노', 3.0], ['카페 라떼', 4.0], ['카푸치노', 4.0]],
    '라떼': [['말차 라떼', 4.0], ['초콜릿 라떼', 4.0], ['카페 라떼', 4.0]],
    '차': [['녹홍피 차', 4.0], ['자몽 차', 4.0], ['레몬 차', 4.0], ['카모마일 차', 4.5]],
    '에이드': [['자몽 에이드', 4.5], ['레모네이드', 4.5], ['청포도 에이드', 4.5]],
    '주스': [['망고 주스', 4.5], ['바나나 주스', 4.5], ['딸기 주스', 4.5], ['키위 주스', 4.5]],
    '스무디': [['녹홍피 스무디', 4.5], ['요거트 스무디', 4.5]],
    '밀크티': [['브라우니 밀크티', 4.5], ['달고나 밀크티', 4.5]]
}

def write_menu_file(menu):
    fpath = os.getcwd()
    fname = fpath + '\\' + "Menu.txt"
    fd = open(fname, 'w')
    for title, mlists in menu.items():
        for mmenu, price in mllists:
            rec = title + '\t' + mmenu + '\t' + str(price) + '\n'
            fd.writelines(rec)
    fd.close()

def read_menu_file():
    global menu
    fpath = os.getcwd()
    fname = fpath + '\\' + "Menu.txt"
    fd = open(fname, 'r')
    mlist = []
    line = fd.readline()  # 한 줄만 읽기
    rec = line.split()
    title, *etc = rec
    save_title = title
    fd.seek(0)
    lcnt = 0
    for line in fd.readlines():  # 한 줄씩 반복하여 읽기
        lcnt += 1
        line = line.rstrip('\n')
        rec = line.split('\t')
        title, mmenu, price = rec
        if save_title != title:
            menu[save_title] = mlist  # 메뉴 사전에 추가
            save_title = title
            mlist = []
        mlist.append([mmenu, float(price)])
    if lcnt > 0:
        menu[save_title] = mlist  # 마지막 항목을 메뉴 사전에 추가

def prt_menu(menu):  # (출력) 모든 (서브카테고리) 메뉴
    print("[[ 메뉴 ]]")
    for title, mlists in menu.items():
        print("## %s ##" % title)
        for menu, price in mllists:
            print("%-10s\t%5.1f" % (menu, price))
        print("")

########## 메인 코드 ##########
write_menu_file(menu)  # 메뉴 사전을 파일에 작성
menu = {}  # 기존 메뉴 사전 삭제
read_menu_file()  # 메뉴 파일을 읽어 메뉴 사전 생성
print(menu)  # 새로운 메뉴 사전 확인
prt_menu(menu)  # 새로운 메뉴 사전 출력
###########################

