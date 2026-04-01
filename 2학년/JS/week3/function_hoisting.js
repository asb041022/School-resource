// 변수 호이스팅
var result = adder(3,4);
//TypeError: adder is not a function
console.log(result);

function adder( a , b ){
    let sum;
    sum =  a + b;
    return sum;
}
//코드 실행시 함수가 선언된곳부터 찾기때문에 여기까지 코드를 돌리면 Error이 뜨지 않음 = 함수 호출의 위치는 중요하지 X
console.log(adder.name);

//추가 예시
function adder( a , b ){
    let sum;
    sum =  a + b;
    return sum;
}
var result; //이래도 상관 X



// 함수 호이스팅
var result = adder(3,4); //7을 받고
console.log(result); //그걸 찍음

function adder( a , b ){
    let sum;
    sum =  a + b;
    console.log(name);
    return sum;
}

// console.log(adder.);
console.log(adder.caller);