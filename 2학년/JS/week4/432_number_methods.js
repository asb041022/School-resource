
// toFixed - 소숫점 이하 n자리 자르기

var num = 12345.6789;
console.log(num.toFixed());            //12345
console.log(num.toFixed(3));           //12345.679

// toString - 스트링으로 변환

var count = 10;
var num = count.toString();             //’10’
console.log(typeof num, typeof count);  //원래 변수는 타입변화 없음
console.log(num, count);

console.log((17).toString());            //’17’
console.log(count.toString(16));         //’a’ - 16진수

// valueOf  - 원시 타입 반환
let numObj= new Number(10);
let num = numObj.valueOf();
console.log(typeof numObj, typeof num)  // object number
console.log(numObj, num)                // [Number: 10] 10

