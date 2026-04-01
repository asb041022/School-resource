const strObj = '{ "name": "Lee", "gender": "male", "age": 20 }';
const strArr = '[1, 5, false]';

// JSON 형식의 문자열 => 객체
const obj = JSON.parse(strObj);
console.log(typeof obj, obj); // object { name: 'Lee', gender: 'male' }

// 문자열 => 배열 객체
const objArray = JSON.parse(strArr);
console.log(typeof objArray, objArray); // object [1, 5, "false"]