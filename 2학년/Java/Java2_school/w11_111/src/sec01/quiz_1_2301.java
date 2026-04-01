package sec01;
import java.util.Arrays;

import sec02.Rectangle;

class Rectangle {
		private int width, height;
		public Rectangle(int width, int height) {
		this.width = width;
		this.height = height;
	}
	public int findArea() {
		return width * height;
	}
	public String toString() {
		return String.format("사각형[폭=%d, 높이=%d]",
		width, height);
	}
}

public class quiz_1_2301 {
	public static void main(String[] args) {
	Rectangle[] rectangles = { new Rectangle(3, 5),
	new Rectangle(2, 10), new Rectangle(5, 5) };
	Arrays.sort(rectangles); //정렬 기준이 없어 오류 발생
	for (Rectangle r : rectangles)
	System.out.println(r);
	}
}
