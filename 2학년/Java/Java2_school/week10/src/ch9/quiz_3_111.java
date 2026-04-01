package ch9;

class MyDate { 
	int year = 2035;
	int month = 12;
	int day = 25;
}
public class quiz_3_111 {
	public static void main(String[] args) {
		MyDate d = null;
		// System.out.printf("%d년 %d월 %d일\n", d.year, d.month, d.day);
		try {
			System.out.printf("%d년 %d월 %d일\n", d.year, d.month, d.day);
		} catch (NullPointerException e) {
			d = new MyDate();
			System.out.printf("%d년 %d월 %d일\n", d.year, d.month, d.day);
		}
	}

}
