var balance = [35000, 25000, 25000];


function withdraw(idx, amount){
    if (balance[idx] > amount)
    {
        balance[idx] -= amount;
        console.log(idx+"번 계정에서" + amount + "원이 인출되었습니다. 잔액은 " + balance[idx] + "원 입니다.");
    }
    else{
        console.log(idx+"번 계정의 잔액이 부족합니다.");
    }
    return balance;
}

function deposit(idx, amount){
    balance[idx] += amount;
    console.log(idx+"번 계정에" + amount + "원이 적립되었습니다. 잔액은 " + balance[idx] + "원 입니다.");
    return balance[idx];
}

deposit(0, 35000);
withdraw(1,5000);
withdraw(2,5000);
withdraw(0,20000);
withdraw(1,12000);
deposit(2, 15000);