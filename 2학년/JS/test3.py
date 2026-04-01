class Node():
    def __init__(self):
        self.data = None
        self.link = None

def printNodes(start):
    current = start
    if current == None:
        return
    print(current.data, end=" ")
    while current.link != None:
        current = current.link
        print(current.data, end=" ")
    print()
    
    
def makeSimpleLinkedList(namePhone):
    global memory, head, current, pre
    print(head)
    
    node = Node()
    node.data = namePhone
    memory.append(node)
    if head == None:
        head = node
        return
    
    current = head
    while current.link != None:
        pre = current
        current = current.link
        if current.data[0] > namePhone[0]:
            pre.link = node
            node.link - current
            return
    
    current.link = node
    
memory = []
head, current, pre = None, None, None
dataArray = [{"지민", "010-111-1111"},{"정국", "010-222-2222"}, {"슈가", "010-444-4444"},{"뷔", "010-000-0000"}]


if __name__ == "__main__":
    node = Node()
    node.data = dataArray[0]
    head = node
    memory.append(node)
    
    for data in dataArray[1:]:
        # pre = node
        node = Node()
        node.data = data
        # pre.link = node
        memory.append(node)
        makeSimpleLinkedList(data)
        
    printNodes(head)
        
    

    
