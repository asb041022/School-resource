
let a = parseFloat("65.5%");
console.log(a);         //65.5

let b = parseInt("15px");
console.log(b)          //15

let c = parseInt("3.14");
console.log(c);         //3

let d = Number("15px"); // d = NaN
if(isNaN(d))
    console.log(d + ": 숫자아님!"); //숫자 아님
else
    console.log(d + ": 숫자임!");

    
