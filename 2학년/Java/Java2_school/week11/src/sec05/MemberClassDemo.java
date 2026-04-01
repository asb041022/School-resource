package sec05;

public class MemberClassDemo {
		private String secret = "공개" ;
		String s = "외부";
		class MemberClass {
			String s = "내부";
			public void show1() {
				System.out.println("내부 클래스");
				System.out.println(secret);
				System.out.println(s);
				System.out.println(MemberClassDemo.this.s);
			}
			// static String s3 = ＂정적 멤버 필드＂;
			// static void show2() {}
			//내부 클래스 내부에 정적변수나 메서드를 포한 할 수 없다. }
			
		}
		
	public static void main(String[] args) {
		MemberClassDemo m = new MemberClassDemo();
		MemberClassDemo.MemberClass m1 = m.new MemberClass();
		//**중첩 클래스를 생성하려면 외부 클래스의 객체를 생성한 후에 생성System.out.println(m1.s);
		m1.show1();
	}
}
