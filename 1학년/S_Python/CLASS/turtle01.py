import turtle

def screenLeftClick(x, y):
    turtle.pendown()
    turtle.goto(x, y)
    
def screenReftClick(x, y):
    turtle.penup()
    turtle.goto(x, y)

turtle.shape('turtle')

turtle.onscreenclick(screenLeftClick, 1)
turtle.onscreenclick(screenLeftClick, 3)

turtle.done()