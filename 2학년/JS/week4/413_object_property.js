

// 프로퍼티 키 이름
var person = {
    first_name : 'Gildong',
    'last-name' : 'Hong', 
    gender : 'male',
    1: 10,
}

// 프로퍼티 값 읽기

console.log(person.first_name);
console.log(person["last-name"]);
console.log(person.gender);

var a = '1';
console.log(person[a]);     // 변수값으로 키이름 사용


// 프로퍼티 값 갱신

person.gender = 'female';
console.log(person['gender']);


// 프로퍼티 값 동적 생성

person.age = 23; 
console.log(person);

// 프로퍼티 삭제

delete person['1'];
console.log(person);

// 프로퍼티 값 순회

for (let x in person){      //x = 프로퍼티 키 //person 안에있는 모든 프로퍼티 키값을 x에 넣어요
    console.log(x, person[x]); //키값과 그 키에 해당하는 프로퍼티 값을 찍음
}

