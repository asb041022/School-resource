members = (('choi',93 ), ('han', 50), ('jung', 92), ('kang', 68), ('kim', 80), ('lee', 90), ('moon', 65), ('na', 100), ('park', 75), ('song', 75))
search = input("검색할 아이디 입력:")

if search in (x[0] for x in members):
    print("가입한 회원입니다.")
else:
    print("회원이 아닙니다.")