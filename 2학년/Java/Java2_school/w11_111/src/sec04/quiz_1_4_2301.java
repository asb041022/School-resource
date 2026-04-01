package sec04;
import java.util.Arrays;

public class quiz_1_4_2301 {
	public static void main(String[] args) {
		String[] strings = { "로마에 가면 로마법을 따르라.", "시간은 금이다.", "펜은 칼보다 강하다." };
		Arrays.sort(strings, (first, second) -> first.length() - second.length());
		for (String s : strings)
			System.out.println(s);
	}
}
