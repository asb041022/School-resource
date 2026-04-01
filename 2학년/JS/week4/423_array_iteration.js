
const arr = ['a', 'b', 'c', 'd'];
arr.foo = 10;               //arr 객체에 프로퍼티 추가
console.log(arr.length);

for (let i = 0; i < arr.length; i++) {
    console.log(i, arr[i]);
}

for (const key in arr) { //arr 배열에서의 key => index 번호?
  console.log('key: ' + key, 'value: ' + arr[key]);
}        // foo 프로퍼티까지 순회                  

for (const item of arr) { //array 의 구문임
    console.log(item);
}

arr.forEach(function(item, index){ //call back 함수 //이건 array 의 메서드
    console.log(index, item);
});






