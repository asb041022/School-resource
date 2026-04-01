var now = new Date();
console.log(now.toLocaleString());

var this_year = now.getFullYear();
var this_month = now.getMonth() + 1;
var this_date = now.getDate();
var this_day = now.getDay();
var day_string = ['일','월','화','수','목','금', '토'];

console.log("년:",this_year);
console.log("월:", this_month);
console.log("일:",this_date);
console.log("요일:",day_string[this_day]);
console.log("시간:",this_time);

// new 없이 Date 생성자 함수 호출

let now = Date();
console.log(typeof now, now); //string Mon Mar 25 2024 00:50:07 GMT+0900 (대한민국 표준시)