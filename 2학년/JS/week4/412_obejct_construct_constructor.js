let account = new Object();		//빈 객체 생성

account.owner = '홍길동';		// owner 프로퍼티 생성 및 초기화
account.code = '1111';
account.balance = 350000;

account.inquiry = inquiry;		// inquiry 메소드 생성
account.deposit = deposit; 
account.withdraw = withdraw;

function inquiry(){return this.balance;}
function deposit(money){
	 this.balance += money; }
function withdraw(money){
         this.balance -= money;
         return money; }

console.log(account.inquiry());
account.deposit(2000);
console.log(account.inquiry());
