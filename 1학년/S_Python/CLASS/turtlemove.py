import turtle
import random

def render(n, outangle, step):
    turtle.pendown()
    for _ in range(n):
        turtle.fd(step)
        turtle.left(outangle)
        
def screenLeftClick(x, y):
    turtle.pendown()
    turtle.goto(x, y)
    
def screenReftClick(x, y):
    turtle.penup()
    turtle.goto(x, y)
def screenMidClick(x, y):
    global r, g, b
    r = random.random()
    g = random.random()
    b = random.random()
    turtle.pencolor((r, g, b))
    turtle.fillcolor((r, g, b))
    
    n = random.randrange(3, 8)
    outangle = 360 / n
    step = random.randrange(10, 150)
    render(n, outangle, step)


turtle.shape('turtle')

turtle.onscreenclick(screenLeftClick, 1)
turtle.onscreenclick(screenReftClick, 3)
turtle.onscreenclick(screenMidClick, 3)


turtle.done()
