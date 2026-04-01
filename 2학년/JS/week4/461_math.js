//pi
Math.PI;      //3.141592653589793

//절대값
Math.abs(-1);       // 1
Math.abs('-1');     // 1
Math.abs('');       // 0

//소수점 이하를 반올림

Math.round(1.4);  // 1
Math.round(1.6);  // 2
Math.round(-1.4); // -1
Math.round(-1.6); // -2
Math.round(1);    // 1
Math.round();     // NaN

// 소수점 이하를 올림

Math.ceil(1.4);  // 2
Math.ceil(1.6);  // 2
Math.ceil(-1.4); // -1
Math.ceil(-1.6); // -1
Math.ceil(1);    // 1
Math.ceil();     // N

//소수점 이하를 내림한 정수를 반환

Math.floor(1.9);  // 1
Math.floor(9.1);  // 9
Math.floor(-1.9); // -2
Math.floor(-9.1); // -10
Math.floor(1);    // 1
Math.floor();     // NaN

//인수의 제곱근을 반환

Math.sqrt(9);  // 3
Math.sqrt(-9); // NaN
Math.sqrt(2);  // 1.414213562373095
Math.sqrt(1);  // 1
Math.sqrt(0);  // 0
Math.sqrt();   // NaN

//거듭제곱을 반환
Math.pow(2, 8);  // 256
Math.pow(2, -1); // 0.5
Math.pow(2);     // NaN

//최대값, 최소값
Math.max(1, 2, 3, 4); // 4
Math.min(1, 2, 3, 4); // 1

// 배열 요소 중에서 최대값 취득
const arr = [1, 2, 3, 4, 5];
Math.max.apply(null, arr); // 5
Math.min.apply(null, arr); // 1

console.log(max, min);