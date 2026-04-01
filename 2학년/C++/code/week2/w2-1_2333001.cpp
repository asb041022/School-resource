#include <iostream>
using namespace std;

class Rectangle {
public:
    int width;
    int height;
    int getArea(); // 면적을 계산하여 리턴하는 함수
    int getGirth(); // 둘레를 계산하여 리턴하는 함수
};

int Rectangle::getArea() {
    return width * height;
}

int Rectangle::getGirth() {
    return 2 * (width + height);
}

int main() {
    Rectangle rect;
    rect.width = 3;
    rect.height = 5;
    cout << "사각형의 면적은 " << rect.getArea() << endl;
    cout << "사각형의 둘레는 " << rect.getGirth() << endl;

    return 0;
}
