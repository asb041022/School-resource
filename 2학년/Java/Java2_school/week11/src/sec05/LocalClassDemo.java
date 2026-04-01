package sec05;

public class LocalClassDemo {
	private String s1 = "외부";
	
	void method() {
		int x = 1;
		//지역 클래스가 참조하는 지역변수는final로 간주class LocalClass {
		String s2 = "내부";
		String s3 = s1;
		public void show() {
			System.out.println("지역 클래스");
			// x = 2;
			//x는 method()지역변수이므로 final이기에 참조가능하나//x는 final이여서 변경 불가
		}	
		LocalClass lc = new LocalClass();
		System.out.println(lc.s2);
		lc.show();
	}
	
	public static void main(String[] args) {
		LocalClassDemo lcd = new LocalClassDemo();
		lcd.method();
	}
}
