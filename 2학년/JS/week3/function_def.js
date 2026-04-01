// 함수 선언문
function adder( a , b ){ //이게 함수 선언
    let sum;
    sum =  a + b;
    return sum;
}

var res = adder(3,4);
console.log(res);



// 함수 표현식
// 기명

//이름이 있음
var adder1 = function adder( a , b ){
    let sum;
    sum =  a + b;
    return sum;
}
// adder(3,4); //ReferenceError: adder is not defined
console.log(adder1(3,3));

var myFunc = adder1; //또다른 함수를 만들어 할당시켜도 잘 돌아감
console.log(myFunc(3,5));


//이름이 없음
var adder1 = function adder( a , b ){ //이건 함수가 선언된게 아닌 adder1에 할당된거임 (함수 선언은 코드1)
    let sum;
    sum =  a + b;
    return sum;
}
// adder(3,4); //ReferenceError: adder is not defined
console.log(adder1(3,3));

var myFunc = adder1;
console.log(myFunc(3,5));

console.log(adder(3,4)); //Error
//=> 함수를 호출할:때는 무조건 함수명으로
//=> 그럼 adder은 언제써요?
    //=>함수 내에서 스스로를 호출할때 (예시는 하단에)
var adder1 = function adder( a , b ){
    let sum;
    adder(3,4); //이럴때 사용
    sum =  a + b;
    return sum;
}




// 함수 표현식
// 익명
var adder = function( a , b ){ 
    let sum;
    sum =  a + b;
    return sum;
}

adder(3,4);

var adder = new Function('a', 'b', 
     'let sum; sum =  a + b; return sum;'  
     );

console.log(adder(3,4));