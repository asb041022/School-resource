members = (('choi', 93), ('han', 50), ('jung', 92), ('kang', 68), ('kim', 80),
          ('lee', 90), ('moon', 65), ('na', 100), ('park', 75), ('song', 75))

scnt = 0  # search counter

def Bi_search(search, members, start, end):
    global scnt
    scnt += 1  # Increment the search counter with each recursive call

    if start > end:  # Base case: search range is invalid, return -1
        return -1

    mid = (start + end) // 2  # Calculate the mid index

    if members[mid][0] == search:  # Base case: found the search value
        return mid
    elif members[mid][0] < search:  # Recursive case: search in the right half
        return Bi_search(search, members, mid + 1, end)
    else:  # Recursive case: search in the left half
        return Bi_search(search, members, start, mid - 1)

search = input(">Enter ID: ")
result = Bi_search(search, members, 0, len(members) - 1)  # Start and end indices are passed
if result == -1:
    print("Not found!")
else:
    print(">>Index : %3d, Value : %s" % (result, members[result][0]))
    print(">>Count of search : %d" % scnt)
