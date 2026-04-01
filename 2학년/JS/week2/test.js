var a=14;
var b = 10 == a+1;
var result = "hello" && b;

console.log(result,"<br>");

let value1 = "5";
var value2 = 9;
let sum = value1 + value2;
let diff = value2 - value1;


console.log(sum);
console.log(diff);


//단축 평가
console.log(0 && "dog"); //0
console.log(1 && "dog"); //dog

console.log(0 || "dog"); //dog
console.log(1 || "dog"); //1

//단축 평가 사용예시
var elem = null;
var value;
if (value) value = elem.value;

//위 코드와 아래 코드는 같은 결과값을 냄
var elem = null;
var value = elem && elem.value;


//