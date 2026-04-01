// lotto  645 추첨 프로그램

let arr = [];

for (let i = 0; i < 6; i++){           //6개 번호
    let m = Math.random() * 45 + 1;    // 1~45.999까지의 실수
    let n = Math.floor(m);              // 1~45까지의 정수
    arr.push(n);
}

console.log(arr);



