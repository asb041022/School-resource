



function factorial(n) {
    if (n < 2) return 1;
    return factorial(n - 1) * n;
}

console.log (factorial(6));


var num = 0;                //전역변수
function testFunc(){
    num++;
    console.log(num);
    //if (num == 10) return;  // 함수 탈출
    testFunc();             // 재귀 함수
}
testFunc();


