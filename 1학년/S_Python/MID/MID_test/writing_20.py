a,b = list(map(int, input().split()))
u_list = sorted([a, b])
sum = 0

for i in range(u_list[0], u_list[-1]+1, 1):
    sum += i
print(sum)

# num1, num2 = map(int, input().split())
# u_list = sorted([num1, num2])
# total_sum = 0

# for i in range(u_list[0], u_list[-1]+1):
#     total_sum += i

# print(total_sum)
