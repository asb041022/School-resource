// 배열 앞 뒤로 데이터 삭제 및 추가

let arr1 = ['사과', '딸기', '키위', '포도', '복숭아'];
let arr2 = ['옥수수', '고구마', '감자'];

let data1 = arr1.shift();  // arr1의 첫번째 데이터 삭제. data1에 삭제된 데이터 반환
let data2 = arr2.pop();   // arr2의 마지막 데이터 삭제. data2에 삭제된 데이터 반환
console.log("arr1 배열 : " , arr1 );
console.log("arr2 배열 : " , arr2 );
console.log("data1 : " , data1 );
console.log("data2 : " , data2 );

arr1.push(data2); // arr1의 마지막 위치에 data2 삽입
console.log(arr1);

arr2.unshift(data1); // arr2의 맨 앞에 data1 삽입
console.log(arr2);