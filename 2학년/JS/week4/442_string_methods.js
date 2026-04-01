//length 프로퍼티
var str='Hello World';
console.log(str.length);             // 11

//charAt(), []
var str='Hello World';
console.log(str.charAt(1));          // 'e'
console.log(str[1]);                 // 'e'

//concat()
var str='Hello';
var constr = str.concat(' ', 'world', '!');
console.log(str)
console.log(constr);

//indexOf
var str='Hello World';
var index = str.indexOf('l');       // 2
console.log(index);

index = str.indexOf('l', 3);        // 3
console.log(index);

//lastIndexOf
index = str.lastIndexOf('o');       // 7
console.log(index);

index = str.lastIndexOf('o', 5);    // 4
console.log(index);

var str='Hello World';
str2 = str.replace('World', 'Lee');     
console.log(str2);

