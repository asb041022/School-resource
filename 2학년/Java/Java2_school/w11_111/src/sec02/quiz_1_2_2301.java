package sec02;
import java.util.Arrays;

class Rectangle implements Comparable<Rectangle> {
	private int width, height;
	public Rectangle(int width, int height) {
		this.width = width;
		this.height = height; 
	}
	public int findArea() {
		return width * height; 
	}
	public String toString() {
		return String.format("사각형[폭=%d, 높이=%d]", width, height);
	}
	public int compareTo(Rectangle o) {
		return height;//메서드오버라이딩return findArea() - o.findArea(); //넓이로 비교
		
	} //객체를 비교해 작으면 음수(-1), 같으면 0, 크면 양수(1)
}
public class quiz_1_2_2301 {
	public static void main(String[] args) {
		Rectangle[] rectangles = { new Rectangle(3, 5),
		new Rectangle(2, 10), new Rectangle(5, 5) };
		Arrays.sort(rectangles); //오류 발생 하지 않음
		for (Rectangle r : rectangles)
		System.out.println(r);
		}
}
