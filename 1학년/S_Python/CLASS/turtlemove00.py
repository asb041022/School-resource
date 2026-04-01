import turtle
import random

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
    

turtle.shape('turtle')

turtle.onscreenclick(screenLeftClick, 1)
turtle.onscreenclick(screenReftClick, 3)
turtle.onscreenclick(screenMidClick, 3)


turtle.done()
