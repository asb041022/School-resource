var balance = [35000, 0, 0];
var owner = ['홍길동','손흥민','류현진'];

function withdraw(name, amount){
    var idx = owner.indexOf(name);
    if (balance[idx] > amount)
    {
        balance[idx] -= amount;
        console.log(owner[idx]+" 계정에서" + amount + "원이 인출되었습니다. 잔액은 " + balance[idx] + "원 입니다.");
    }
    else{
        console.log(owner[idx]+" 계정의 잔액이 부족합니다.");
    }
    return balance;
}

function deposit(name, amount){
    var idx = owner.indexOf(name);
    balance[idx] += amount;
    console.log(owner[idx]+" 계정에" + amount + "원이 적립되었습니다. 잔액은 " + balance[idx] + "원 입니다.");
    return balance[idx];
}

function inquiry(name){
    var idx = owner.indexOf(name);
    return balance[idx];
}

deposit('홍길동', 35000);
withdraw('손흥민',5000);
withdraw('류현진',5000);
withdraw('홍길동',20000);
withdraw('손흥민',12000);
deposit('류현진', 15000);