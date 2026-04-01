
//시간 측정 함수
function timecheck() {
    let today = new Date();
    let weekend = ["일요일", "월요일", "화요일", "수요일", "목요일", "금요일", "토요일"];

    //년월일 부분
    let date = today.getFullYear() + "년 " + (today.getMonth() + 1) + "월 " + today.getDate() + "일";

    //요일 부분
    let Week = weekend[today.getDay()];

    //출력 부분
    document.getElementById("timePrn").innerHTML = date + " (" + Week + ")";
}
    //윈도우 시작시 날짜 측정 함수 즉시 실행
window.onload = function() {
    timecheck();
};



  // 정답 체크 함수
function checkAnswer(number) {
    let correctAnswer;

    if (number === 1) {
      // 첫 번째 수식
      let a = 123;
      let b = "45";
      correctAnswer = (10 + parseInt(b) + "ab").toString();
    } else if (number === 2) {
      // 두 번째 수식
      let a = 123;
      let b = "45";
      correctAnswer = ((a > 100) ? a : b).toString();
    }
  
    // 사용자 입력 값
    const userInput = document.getElementById(`res${number}`).value;
  
    // 정답 확인 및 알림창으로 표시
    if (userInput === correctAnswer) {
      alert("정답입니다!");
    } else {
      alert("틀렸습니다. 답은 " + correctAnswer + ".");
    }
}
  

