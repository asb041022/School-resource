//리터럴
var account1 = {
    owner : "ahn",
    balance : 2000,
    inquiry :  inquiry
}
console.log(account);

function inquiry() {
    return this.balance;
}

//Object() 생성자 함수

let account = new Object();

account.owner = "ahn";
account.balance = 2000;
account.inquiry = inquiry;

function inquiry() {
    return this.balance;
}

console.log(account);

//프로토타입
fucntion account (owner) {
    this.owner = owner;
    balance = 0;
    this.inquiry = function inquiry() {return this.balance;}
}

let account = new account("ahn", 2000);

