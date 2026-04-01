package sec03;

public class Cup<T> {
	//여러 문장
	private T beverage;
	public T getBeverage() {
		return beverage;
	}
	public void setBeverage(T beverage){
		this.beverage = beverage;
	}
	}

public class quiz_4_2_1 {
	public static void main(String[] args) {
		Cup<Beer>c = new Cup<Beer>(); //Beer타입의 Cup객체 생성
		c.setBeverage(new Beer());
		Beer b1 = c.getBeverage(); //타입 변환이 필요 없음
		// c.setBeverage(new Boricha());
		// 오류 이유???
		b1 = c.getBeverage(); }
}
