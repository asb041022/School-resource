

function outer(param) {
    var outerVar = param;
    function inner() {
      var innerVar = 'choi';
      console.log(outerVar + ' ' + innerVar); // Hello choi
    }
    inner();
    console.log(outerVar + ' ' + innerVar);
    // ReferenceError: innerVar is not defined
}
outer('Hello');
inner();    //ReferenceError: inner is not defined
