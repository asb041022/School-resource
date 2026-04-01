package sec03;
import java.util.Arrays;
import java.util.Comparator;

public class quiz_1_3_2301 {
	public class ComparatorDemo {
		public static void main(String[] args) {
			String[] strings = { "로마에 가면 로마법을 따르라.", "시간은 금이다.", "펜은 칼보다 강하다." };
			Arrays.sort(strings, new Comparator<String>() {
				//부모 클래스 객체 생성
				public int compare(String first, String second) {
					return first.length() - second.length();
				} // 자식클래스 선언으로 한번만 사용되고
				//자식클래스 이름 없는 익명 클래스로 구현
			});
			for (String s : strings)
				System.out.println(s);
		}
	}
}
