package quiz;

interface UseThis { void use(); }

public class quiz_1_3 {
	public void lambda() {
		String hi = "Hi!";
		UseThis u1 = new UseThis() { //익명 클래스
			public void use() {
				System.out.println(this); //UserThis의 자식인 익명 개체// hi = hi + “ Lambda.”; //지역변수 final이여서 오류
			}
		};
		u1.use();
		UseThis u2 = () -> { //람다식
			System.out.println(this); //UserThisDemo 객체 의미
			// hi = hi + " Lambda."; //지역변수 final이여서 오류
		};
		u2.use();
	}
	public String toString() {
		return "UseThisDemo";
	}
	
	public static void main(String[] args) {
		int one = 1;
		new UseThisDemo().lambda();
		// Comparator<String> c = (one, two) -> one.length() - two.length();
	}
}
