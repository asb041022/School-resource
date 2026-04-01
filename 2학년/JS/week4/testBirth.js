var input = prompt("생년월일 입력 yyyy-mm-dd hh:mm:ss 형식으로 입력");
var birthObj = new Date(input);
var now = new Date();

var timeDiff = now - birthObj;
console.log(timeDiff);