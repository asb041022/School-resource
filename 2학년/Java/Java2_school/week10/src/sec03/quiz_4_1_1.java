package sec03;

public class Beverage { }

public class Beer extends Beverage { }

public class Boricha extends Beverage { }

public class Cup {
	private Object beverage;
	public Object getBeverage() {
	return beverage; }
	public void setBeverage(Object beverage) {
	this.beverage = beverage; }
}

public class quiz_4_1_1 {
	public static void main(String[] args) {
		Cup c = new Cup();
		c.setBeverage(new Beer());//어떤 객체도 가능
		Beer b1 = (Beer) c.getBeverage();//Beer타입으로 변환
		c.setBeverage(new Boricha()); //가능하나 c 객체 모름
		// b1 = (Beer) c.getBeverage(); //변환 불가, 실행오류 }
	}
}
