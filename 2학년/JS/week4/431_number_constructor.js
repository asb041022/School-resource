
//Number 객체 : Number() 생성자 함수로 생성
var x = new Number(123);        //123
var y = new Number('123');      //123
var z = new Number('str');      //NaN

console.log(x); // 123
console.log(y); // 123
console.log(z); // NaN

// new 없이 사용 원시타입으로 저장 
var num = Number('123');
console.log(num);
console.log(typeof num);

// 원시 타입과 Number 객체 비교
var x = 123;                //원시타입
var y = new Number(123);    //Wrapper 객체

console.log(x == y);        // true
console.log(x === y);       // false

console.log(typeof x);      // number
console.log(typeof y);      // object
