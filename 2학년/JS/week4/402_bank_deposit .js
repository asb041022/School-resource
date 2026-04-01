/*  deposit 함수 추가 */

var balance = 35000;

function withdraw(amount){
    if (balance > amount)
    {
        balance -= amount;
        console.log(amount + "원이 인출되었습니다. 잔액은 " + balance + "원 입니다.");
    }
    else{
        console.log("잔액이 부족합니다.");
    }
    return balance;
}

function deposit(amount){
    balance += amount;
    console.log(amount + "원이 적립되었습니다. 잔액은 " + balance + "원 입니다.");
    return balance;
}

deposit(35000);
withdraw(5000);
withdraw(5000);
withdraw(20000);
withdraw(12000);
deposit(15000);