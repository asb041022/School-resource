package ch13;

import java.io.IOException;

public class IOStreamDemo {
	public static void main(String[] args) throws IOException {
		int b, len= 0;
		int ba[] = new int[100];
		System.out.println("--- 입력 스트림 ---");
		
		while((b= System.in.read()) != '\n') {
			System.out.printf("%c(%d)", (char) b, b);
			ba[len++] = b;
		}
		
		System.out.println("\n\n--- 출력 스트림 ---");
		
		for(int i= 0; i< len; i++)
			System.out.write(ba[i]);
		System.out.flush(); // System.out.close();
		//버퍼에 남아있는 데이터를 비워 표준 출력 장치로 전송한다.
		// flush()대신에 주석 처리된 close()도 무방하다. }
	}
}
