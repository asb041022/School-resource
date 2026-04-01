# col = int(input())
# row = int(input())

# arr = [[0]*col]*row
# arr[0][0] = 1
# print(arr)

row = int(input("행 개수는? "))
col = int(input("열 개수는? "))
arr = [ [0]*col ]*row
arr
arr[0][0], arr[0][1] = (1, 2)
arr # [[1, 2, 0, 0], [1, 2, 0, 0], [1, 2, 0, 0]]
arr = [ [0 for j in range(col)] for i in range(row)]
arr[0][0], arr[0][1] = (1, 2)
arr # [[1, 2, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0]]