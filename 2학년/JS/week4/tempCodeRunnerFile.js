var input = "2000-12-17 11:00:00"
var birthObj = new Date(input);
var now = new Date();

var timeDiff = now - birthObj;
console.log(timeDiff);