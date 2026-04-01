
/* array element search methods */

//includes
const arr = [1, 2, 3, 4, 2, 6];
console.log(arr.includes(2));                //true
console.log(arr.includes('dog'));           //false
console.log(arr.includes(2, 5));           //false

//indexOf
const arr2 = [1,2,3,2,4];
console.log(arr2.indexOf(2));                //1
console.log(arr2.indexOf(2, 2));             //3
console.log(arr2.indexOf(5));                //-1 못찾음

//lastIndexOf
console.log(arr2.lastIndexOf(2));           //3
console.log(arr2.lastIndexOf(2,2));         //1

//find, findIndex, 
const arr3 = [5, 12, 8, 130, 44]; 
console.log(arr3.find((elem) => elem > 10));            // 10보다 큰 것? 12
console.log(arr3.findIndex((elem) => elem > 10));       // 10보다 큰 element의 index = 1
console.log(arr3.findLast((elem) => elem > 45));        // 45보다 큰 것 뒤에서 부터 검색?  130
console.log(arr3.findIndex((elem)=> elem > 45));         // 3
