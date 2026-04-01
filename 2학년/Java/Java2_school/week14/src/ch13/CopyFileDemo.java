package ch13;
import java.io.*;
public class CopyFileDemo {
	public static void main(String[] args) {
		String input = "D:\\temp\\org.txt";
		String output = "D:\\temp\\dup.txt";
		
		try (FileInputStream fis = new FileInputStream(input);
			FileOutputStream fos = new FileOutputStream(output)) {
			int c;
			while ((c = fis.read()) != -1) //한 바이트씩 읽고, 한 바이트씩 쓴다. 
				fos.write(c);
		} catch (IOException e) {
		}
	}
}
