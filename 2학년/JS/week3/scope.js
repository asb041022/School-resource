
var x = 'global';   //전역 스코프, 전역변수

function foo() {
  var x = 'local';  // 지역스코프, 지역변수
  console.log(x);
}

foo();          // local
console.log(x); // global

//내부함수의 스코프

var x = 'global';

function foo() {
  var x = 'local';
  console.log(x);

  function bar() {  // 내부함수
    console.log(x); // ?
  }

  bar();
}
foo();
console.log(x); // ?