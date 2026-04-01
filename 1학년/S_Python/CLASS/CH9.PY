import os

fpath = os.getcwd() #File path 얻가
infname = input("출력할 파일명을 입력: ")
fname = fpath + '\\' + infname.strip()
print(fname)

mlist= []  #파일로쓰기용임시리스트
while True:    #키보드입력값으로리스트생성
    inmember= list(input("> 성명성별나이(입력): ").split())
    if len(inmember) == 0:    #입력종료
        break
    mlist.append(inmember)