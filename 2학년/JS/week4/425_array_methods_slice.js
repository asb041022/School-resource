//slice
let nums = [1,2,3,4,5,6,7];

result = nums.slice(2, 4); // 인덱스2 부터 4 미만의 요소 반환
console.log("nums 배열 : " , nums);
console.log("반환된 배열 : " + result);


//splice
result = nums.splice(2); // 인덱스2 부터 끝까지 삭제
console.log("nums 배열 : " + nums);
console.log("반환된 배열 : " + result );

let chars = ["a", "b", "c", "d", "e"];
result = chars.splice(2, 1); // 인덱스2 부터 1개 요소 삭제
console.log("chars 배열 : " + chars );
console.log("반환된 배열 : " + result );

let chars2 = ["v", "w", "x", "y", "z"];
result = chars2.splice(2, 1, "a"); // 인덱스2 부터 1개 요소를 삭제 후 "a" 요소 추가
console.log("chars2 배열 : " , chars2 );
console.log("반환된 배열 : " , result)

let chars3 = ["v", "w", "x", "y", "z"];
result = chars3.splice(1, 2, "a", "b"); // 인덱스1 부터 2개 요소를 삭제 후 차례로 "a","b" 요소 추가
console.log("chars2 배열 : " , chars3 );
console.log("반환된 배열 : " , result)