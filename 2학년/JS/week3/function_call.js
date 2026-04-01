
// 함수 표현식
// 기명

var adder_func = function adder( a , b ){
    let sum;
    sum =  a + b;
    return sum;
}

adder_func(3,4);
adder(3,4); //ReferenceError: adder is not defined

