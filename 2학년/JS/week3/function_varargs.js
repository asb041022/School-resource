
// 가변인수 함수

var adder = function adder(){
    var sum = 0;
    for (var i=0; i < arguments.length ; i++)
        sum += arguments[i];
    return sum;
}

console.log(adder(3));        // 3
console.log(adder(3,4));        // 7
console.log(adder(3,4,5));        // 12
console.log(adder(3,4,5,6));        // 18
console.log(adder(3,4,5,6,7));        // 25


