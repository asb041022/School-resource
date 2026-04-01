members = ('choi', 93), ('han', 58), ('jung', 100), ('kang', 68), ('kim', 68), 
('lee', 100), ('moon', 65), ('na', 100), ('park', 75), ('song', 75)
grades = (["A+", [100, 95]], ["A", [94, 90]], ["B+", [89, 85]], ["B", [84, 80]],
["C+", [79, 75]], ["C", [74, 70]], ["D+", [69, 65]], ["D", [64, 60]],
["F", [59, 0]])

'''
#최고점 찾기
smax = max(list(scr for id, scr in members))
print(smax)
#members에서 smax와 같은 회원 검색 출력
for id, scr in members:
    if scr == smax:
        print(id, scr)
'''
'''
def find_grade():
    ingrade = input("Grade 입력: ")
    ingrade = ingrade.upper() #대문자로 변환
    for grade, zone in grades: #zone은 리스트형
        if grade == ingrade:
            print("%s : %d~%d" %(grade, zone[1], zone[0]))

def find_zone():
    inscore = int(input("Score 입력: "))
    for grade, zone in grades: #zone은 리스트형
        if inscore >= zone[1] and inscore <= zone[0]:
            print("%d : %s" %(inscore, grade))
            
for id, scr in members:
    print("%10s : %3d [%2s]" %(id, scr, find_grade(scr)))
'''

def find_grade(inscore):
    for grade, zone in grades: #zone은 리스트형
            if inscore >= zone[1] and inscore <= zone[0]:
                return grade
for id, scr in members:
    print("%10s : %3d [%2s]" %(id, scr, find_grade(scr)))
    
    
