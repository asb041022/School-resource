package ch13; //예외처리 방법2 => 자동 자원 반납
import java.io.*;
public class quiz_1_2_13 {
	public static void main(String[] args) {
		String input = "D:\\Temp\\org.txt";
		String output = "D:\\Temp\\dup.txt";
		try (FileInputStream fis = new FileInputStream(input);
			FileOutputStream fos = new FileOutputStream(output)) {
			int c;
			while ((c = fis.read()) != -1) //한 바이트씩 읽고, 한 바이트씩 쓴다.
				//끝에 -1 꼭 넣어줘야함
				{System.out.print((char) c); fos.write(c); }
		} catch (IOException e) { }
	} // 자동으로 close()메서드를 호출한다. 
}
