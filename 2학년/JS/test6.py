def isQueueFull():
    global SIZE, queue, front, rear
    if(rear==SIZE-1):
        return True
    else:
        return False
    
if __name__ == "__main__":
    SIZE = 5
    queue = ["나는","말하는","감자","아니면","고구마"]
    front = -1
    rear = 4
    
print("큐가 꽉 찼는지 여부 => ", isQueueFull())