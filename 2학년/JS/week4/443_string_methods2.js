
//substring - 부분 문자열
var str = 'Hello World'; 
console.log(str.substring(1, 4));       // ell 
console.log(str.substring(4, 1));       // ell - 인덱스 크기가 바뀌면 뒤집어서 실행 
console.log(str.substring(4));          // o World 
console.log(str.substring(-2));         // Hello World - 음수면 0으로 대치후 실행

//slice - 부분 문자열
var str = 'Hello World'; 
console.log(str.slice(-4));             // orld  - 음수는 뒤에서 부터 substring과 같음

//split - tokenizing
var str = 'How are you doing?';
console.log(str.split(' '));            //[ 'How', 'are', 'you', 'doing?’ ]
console.log(str.split(''));             //모든 문자분리

// toLowerCase(), toUpperCase() - 소문자로, 대문자로 변환
var str = 'Hello World'; 
console.log(str.toLowerCase());         //hello world
console.log(str.toUpperCase());         //HELLO WORLD

//trim - 앞뒤 공백문자 제거
var str='  Hello  ';
console.log(str.trim());                // Hello

//repeat - 반복해서 복제
var str='Hello';
console.log(str.repeat(3));             // HelloHelloHello

//includes - 포함여부 확인
const str = 'Hello World'; 
console.log(str.includes('llo'));       //true
console.log(str.includes('Wow'));       //false
