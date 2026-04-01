package quiz;
import java.util.ArrayList;
import java.util.List;
public interface CarConsumer1 { //④⑤⑥ //자동차 출력정보
	void apply(Car car); }

public class quiz_1_5 {
	public static void main(String[] args) {
		List<Car> dieselCars = findCars(Car.cars, c -> !c.isGasoline());
		System.out.println("디이젤 자동차 = " + dieselCars);
		List<Car> oldCars = findCars(Car.cars, c -> c.getAge() > 10);
		System.out.println("오랜된 자동차 = " + oldCars);
		List<Car> oldDieselCars = findCars(Car.cars, c -> c.getAge() > 10
		&& !c.isGasoline());
		System.out.println("오래된 디이젤 자동차 = " + oldDieselCars);
		System.out.print("디이젤 자동차 = ");
		printCars(dieselCars, c -> System.out.printf("%s(%d) ",
		c.getModel(), c.getAge()));
		System.out.print("\n오래된 자동차 = ");
		printCars(oldCars, c -> System.out.printf("%s(%d, %d) ",
		c.getModel(), c.getAge(), c.getMileage()));
	}
	public static List<Car> findCars(List<Car> all, CarPredicate cp) {
		List<Car> result = new ArrayList<>(); //요구조건 맞는 객체 저장위해
		for (Car car : all) {
			if (cp.test(car))
			//test()메서드의 구현 내용은 초록색 람다식으로 제공
				result.add(car);
		}
		return result; 
	}
		public static void printCars(List<Car> all, CarConsumer1 cc) { 
			for (Car car : all) {
				cc.apply(car);
				//apply()메서드의 구현 내용은 위 하늘색 람다식으로 제공
			}
		}
}
