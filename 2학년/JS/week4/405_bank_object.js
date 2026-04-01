
var account1 = {
    balance : 35000,
    owner : '홍길동',
    withdraw : withdraw, //withdraw라는 값에 withdraw라는 함수를 넣어준거임
    /* 이거랑 위 코드랑 같은 의미임
    withdraw : function withdraw(amount){
    //     if (this.balance > amount)
    //     {
    //         this.balance -= amount;
    //         console.log(this.owner+ " 계좌에서 " + amount + "원이 인출되었습니다. 잔액은 " + this.balance + "원 입니다.");
    //     }
    //     else{
    //         console.log("잔액이 부족합니다.");
    //     }
    //     return this.balance;
    }*/
    deposit : deposit,
    inquiry : inquiry
}

var account2 = {
    balance : 25000,
    owner : '손흥민',
    withdraw : withdraw,
    deposit : deposit,
    inquiry : inquiry
}

var account3 = {
    balance : 15000,
    owner : '류현진',
    withdraw : withdraw,
    deposit : deposit,
    inquiry : inquiry
}
// 5000원 인출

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

function inquiry(){
    return this.balance;
}

account1.deposit(35000);
account2.withdraw(5000);
account3.withdraw(5000);
account1.withdraw(20000);
account2.withdraw(12000);
account3.deposit(15000);