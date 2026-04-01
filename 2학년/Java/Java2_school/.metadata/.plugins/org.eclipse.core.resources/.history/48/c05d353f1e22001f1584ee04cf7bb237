package ch13; //예외처리 방법1 => 자원 반환 필요
import java.io.*;
public class quiz_1_1_13 {
	public static void main(String[] args) {
		String input = "D:\\Temp\\org.txt";
		String output = "D:\\Temp\\dup.txt";			
		
		try {FileInputStream fis = new FileInputStream(input);
			FileOutputStream fos = new FileOutputStream(output);
			int c;
			while ((c = fis.read()) != -1) //한 바이트씩 읽고, 한 바이트씩 쓴다. 
				{System.out.print((char) c); fos.write(c); }
		fis.close(); fos.close();
		} catch (IOException e) { }
	} 
}

