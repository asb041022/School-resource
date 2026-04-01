package sec02;
import java.util.*;

public class quiz6_식별자 {	
	public static void main(String[] args) {
	// 문자열만 삽입가능한 ArrayList 컬렉션 생성
	ArrayList<String> a = new ???<String>();
	// 키보드로부터 4개의 이름 입력받아 ArrayList에 삽입
	Scanner scanner = new Scanner(System.in);
	for(int i=0; i<4; i++) {
		System.out.print("이름을 입력하세요>>");
		String s = scanner.next(); // 키보드로부터 이름 입력
		a. ???(s); // ArrayList 컬렉션에 삽입
	}
	// ArrayList에 들어 있는 모든 이름 출력
	for(int i=0; i<a.size(); i++) {
		// ArrayList의 i 번째 문자열 얻어오기
		String name = a. ???(i);
		System.out.print(name + " ");
	}	
}
