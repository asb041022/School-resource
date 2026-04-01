

var count = 0; 
var clock = setInterval(function(){ // 1초마다 실행
    console.log(++count + "초 경과");
    }, 1000);

setTimeout(function(){ // 10초 후 실행
    clearInterval(clock);
    }, 11000);


    