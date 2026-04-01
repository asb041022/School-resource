'''
1. 어떤 변수를 사용할것인지
2. 반복 조건은?
3. while문과 for문중에서 어떤게 적합할까
'''
'''
들어가야할 내용
1. 거북이가 더 뒤에 있을때도 맞게 나오는지
2. 토끼가 몇분 후에 거북이를 앞설 수 있는지
3. 앞설때까지 토끼가 달린 거리는?
'''
pos_t = int(input("거북이 위치(m) : ")) #거북이 위치
pos_r = int(input("토끼 위치(m) : ")) #토끼 위치
t = 0
#토끼가 앞섬 => break => for문을 쓸필요가 없음 = while문 사용
while pos_r <= pos_t: #반복 조건
    #반복 처리 문장
    pos_r += 45 #1분에 45m 달리고 #[반복 증감]
    pos_t =+ 11 #1분에 11m 달린다 #[반복 증감]
    t = t + 1 #1분 경과
    print(">>[Min: %d] pos_r : %dm, pos_t: %dm" % (t, pos_r, pos_t))

#print(">>[Min: %d] pos_r : %dm, pos_t: %dm" %(t, pos_r, pos_t))