
// 배열의 생성 - 배열 리터럴
const emptyArr =[];
console.log(emptyArr);
const arr = [ 'zero', 'one', 'two', 'three', 'four'];
console.log(arr);

// 배열 요소값 
console.log(arr[3]);

// 배열의 생성 - Array() 생성자 함수
const emptyArr2 = new Array();
console.log(emptyArr2);
const arr2 = new Array('zero', 'one', 'two', 'three', 'four');
console.log(arr2);

const arr3 = new Array(3);      //요소 갯수(length)
console.log(arr3);
const arr4 = new Array(1,2,3);  // 배열 요소 데이터
console.log(arr4);

// 다양한 형식의 배열요소

const misc = [
    'string',
    10,
    true,
    null,
    undefined,
    NaN,
    Infinity,
    [1,2,3],
    { object: true },
    a=> a*a    //function f(a) {return a*a}
  ];
  
  console.log(misc); // 10

