
function Account(balance, owner) { //function 생성 = 객체 생성
    this.balance = balance;  //지금 생성되고 있는 객체의 프로퍼티 객체라는걸 알려주기 위해 this 사용 (안쓰면? 외부에 선언된 balance와 헷갈림)
    this.owner = owner;
    this.withdraw = withdraw;
    this.deposit = deposit;
}

var account = new Account(35000,'홍길동'); //new 연산자로 생성자 함수 호출
var account2 = new Account(25000,'손흥민');
var account3 = new Account(25000,'류현진');

function withdraw(amount){
    if (this.balance > amount)
    {
        this.balance -= amount;
        console.log(this.owner+ " 계좌에서 " + amount + "원이 인출되었습니다. 잔액은 " + this.balance + "원 입니다.");
    }
    else{
        console.log("잔액이 부족합니다.");
    }
    return this.balance;
}

function deposit(amount){
    this.balance += amount;
    console.log(this.owner+ " 계좌에 " + amount + "원이 적립되었습니다. 잔액은 " + this.balance + "원 입니다.");
    return this.balance;
}

account.deposit(35000);
account2.withdraw(5000);
account3.withdraw(5000);
account.withdraw(20000);
account2.withdraw(12000);