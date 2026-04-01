package sec05;

class Icon { //클래스의 멤버로 선언된 중첩 인터페이스
	interface Touchable {
	void touch();
	}
}

public class InnerInterfaceDemo implements Icon.Touchable {
	// Icon.Touchable 는 Icon 클래스의 멤버 Touchable 인터페이스 의미
	public void touch() { //메서드 오버라이딩
		System.out.println("아이콘을 터치한다.");
	}
	public static void main(String[] args) {
		Icon.Touchable btn = new InnerInterfaceDemo();
		// 부모 자식
		btn.touch();
	}
}