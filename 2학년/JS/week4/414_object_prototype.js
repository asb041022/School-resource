
function Account(owner, code){		// Account 프로토타입 선언
    this.owner = owner; 			// owner 프로퍼티 생성 및 초기화
    this.code = code;
    this.balance = 0;
    this.__proto__.bankname = '부천은행';
    this.inquiry = function(){return this.balance}; // inquiry 메소드 생성
    this.deposit = function(money){ this.balance += money }; 
    this.withdraw = function withdraw(money){
        this.balance -= money;
         return money; }
}


let account = new Account('홍길동','1111');	//Account 객체 생성
let account2 = new Account('손흥민','2222');	//Account 객체 생성

//프로토타입 객체에 interest 프러퍼티 추가
account.__proto__.interest = 3;
console.log(account.interest);
console.log(account2.interest);

//프로토타입 객체에 owner 프로퍼티 추가
Account.prototype.owner = "아무개";
console.log(account.owner);
console.log(account2.owner);
console.log(account.__proto__.owner);
console.log(account2.__proto__.owner);

console.log(account.bankname);
console.log(account2.bankname);






