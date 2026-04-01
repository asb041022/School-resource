package sec02;
public class TryCatch1Demo {
public static void main(String[] args) {
		int[] array = { 0, 1, 2 }; //1
		try {
			System.out.println("마지막 원소 => " + array[3]); //2
			System.out.println("첫 번째 원소 => " + array[0]);//실행X
		} catch (ArrayIndexOutOfBoundsException e) { //3
			System.out.println("원소가 존재하지 않습니다."); //4
		}
		System.out.println("어이쿠!!!"); //5
	}
}