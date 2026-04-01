#include <iostream>
using namespace std;

class TV {
public:
    int channel; // 채널 번호
    int volume; // 음량 크기

    // 멤버 함수 선언
    void incChannel(int n); // 채널 n만큼 증가
    void decChannel(int n); // 채널 n만큼 감소
    void incVolume(int n); // 음량 n만큼 증가
    void decVolume(int n); // 음량 n만큼 감소
};

// 멤버 함수 정의
void TV::incChannel(int n) {
    channel += n;
}

void TV::decChannel(int n) {
    channel -= n;
} 

void TV::incVolume(int n) {
    volume += n;
}

void TV::decVolume(int n) {
    volume -= n;
}

int main() {
    TV mytv;
    mytv.channel = 7;
    mytv.volume = 10;
    mytv.incChannel(3);
    mytv.decVolume(5);
    cout << "현재 채널번호: " << mytv.channel << endl;
    cout << "현재 음량: " << mytv.volume << endl;

    return 0;
}
