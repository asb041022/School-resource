
// 함수 표현식
// 기명

var adder = function adder( a , b ){
    let sum;
    sum =  a + b;
    console.log (a + " " + b)
    console.log(arguments);
    return sum;
}

console.log(adder(3,4,7));        // 7

