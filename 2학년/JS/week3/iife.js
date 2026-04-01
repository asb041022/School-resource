var adder = function adder(a,b){
    var sum;
    sum = a + b
    return sum;
}

(function adder(a,b){
    var sum;
    sum = a + b
    return sum;
})(3,4)


//기명 즉시실행함수
 () => { return a + b;
}


//익명 즉시실행함수
(function(a,b){
    var sum;
    sum = a + b
    return sum;
})(3,4);


var mul = (function()
{
    var sum=0;
    for (var i=0; i < arguments.length; i++)
        sum += arguments[i];
    return sum;
})(1,2,3,4,5);

console.log(mul);



