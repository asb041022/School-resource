
// 함수 표현식
// 기명

var adder = function adder( a , b = 15 ){ //b가 입력이 안되면(undefined) 15로 가자
    let sum;
    sum =  a + b;
    console.log(arguments);
    return sum;
}
console.log(adder(3, 4, 5));    // 7

console.log(adder());           // NaN
console.log(adder(3));          // 18
console.log(adder(3,4));        // 7
console.log(adder(3, 4, 5));    // 7
console.log(adder.arguments);


var myfunc = new Function()


printf ("안녕하세요 %s %d %s", a, b, c, d)