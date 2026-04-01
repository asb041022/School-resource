


const str = 'Lee';                  //string 원시 타입
let strObj = new String('Lee');     //String 객체
console.log(strObj); // String {0: 'L', 1: 'e', 2: 'e', length: 3, [[PrimitiveValue]]: 'Lee'}
console.log(strObj.length);
console.log(str.length);
//원시타입에 객체도 아닌데 length가 찍히네..? 왜?
// => .을 찍는순간 string 객체를 만들고 str값을 넣은 후 객체 타입으로 바꿔 length가 찍힘

console.log(str == strObj);  // true 표시만 같음 true
console.log(str === strObj); // false 표시와 데이터 타입이 모두 같아야 true
//하나는 string 원시 타입, 하나는 object 타입으로 다름

console.log(typeof str);    // string
console.log(typeof strObj); // object

strObj = new String(1);
console.log(strObj); // String {0: '1', length: 1, [[PrimitiveValue]]: '1'}