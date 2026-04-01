package sec02;
public class TryCatch2Demo {
	public static void main(String[] args) {
	int dividend = 10;
	try {
		int divisor = Integer.parseInt(args[0]);
		System.out.println(dividend / divisor);
	} catch (ArrayIndexOutOfBoundsException e) { //main의 인수가X
		System.out.println("원소가 존재하지 않습니다.");
	} catch (NumberFormatException e) { // 숫자로 바꿀수 없을 때
		System.out.println("숫자가 아닙니다.");
	} catch (ArithmeticException e) { //0으로 나눌수 없을 때
		System.out.println("0으로 나눌 수 없습니다.");
	} finally {
		System.out.println("항상 실행됩니다."); //항상 실행
	}
	System.out.println("종료.");
	}
} // 다중 catch 블록일 때 catch블록의 순서대로 비교한다