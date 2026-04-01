for dan in range(2, 9+1, 1):
    print(" <%d단> " %dan, end='\t')
    print()
    for i in range(1, 9+1, 1): #곱수
        for dan in range(2, 9+1, 1): #단수
            print("%d x %d=%2d" %(dan, i, dan*i), end='\t')
        print()