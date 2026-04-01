let arr1 = ['사과', '딸기', '키위', '포도', '복숭아'];
let arr2 = ['옥수수', '고구마', '감자'];

let result;

//join
result = arr1.join("-");  // return string
console.log(result, typeof result);
console.log(arr1);        // 내용 변화 없음

//concat
result = arr1.concat(arr2);  //return new Array
console.log(result, typeof result);
console.log(arr1);        // 내용 변화 없음

//sort
let arr3 = [1, 3, 7, 2, 6, 4, 5];
let arr4 = ['사과', '딸기', '키위', '포도', '복숭아'];
arr3.sort();              //오름차순
console.log(arr3);        // 내용 변화됨
arr4.sort((a,b)=>b-a);    // 내림차순
console.log(arr4);        // 내용 변화됨

//reverse
arr4.reverse();
console.log(arr4);        // 내용 변화됨

