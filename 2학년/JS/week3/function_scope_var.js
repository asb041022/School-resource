
function add(num1, num2){
    var result=0
    result = num1 + num2;
    return result;
}
//console.log(result);

var result = add(10, 20); // result 변수 선언, 함수 호출
console.log("합계 결과는 "+ result);

result = 55; // result 변수 재할당
console.log("재할당 결과는 " + result );

var result = 1000; // result 변수 재선언
console.log("재선언 결과는 " + result);

if (true){
    var result = 500;       //전역 재선언, 재할당
}
console.log("블럭내 재선언 결과는 " + result);