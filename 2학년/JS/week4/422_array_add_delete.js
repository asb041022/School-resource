
//배열 요소의 추가

const arr = [];
console.log(arr[0]); // undefined
console.log(arr.length); // 0

arr[1] = 1;
arr[3] = 3;

console.log(arr); // [ empty, 1, empty, 3 ]
console.log(arr.length); // 4

// 배열 요소의 삭제
const arr = [0,1,2,3,4];

// 요소의 값만 삭제된다
delete arr[2]; // [ 0, 1, empty, 3, 4 ]
console.log(arr);
console.log(arr.length); // 4
