var account = 35000;

// 5000원 인출

function withdraw_5000(){
    if (account > 5000)
    {
        account -= 5000;
        console.log(5000 + "원이 인출되었습니다. 잔액은 " + account + "원 입니다.");
    }
    else{
        console.log("잔액이 부족합니다.");
    }
}

withdraw_5000();
withdraw_5000();

//20000원 인출
if (account > 20000)
{
    account -= 20000;
    console.log(20000 + "원이 인출되었습니다. 잔액은 " + account + "원 입니다.");
}
else{
    console.log("잔액이 부족합니다.");
}

//12000원 인출
if (account > 12000)
{
    account -= 12000;
    console.log(12000 + "원이 인출되었습니다. 잔액은 " + account + "원 입니다.");
}
else{
    console.log("잔액이 부족합니다.");
}
