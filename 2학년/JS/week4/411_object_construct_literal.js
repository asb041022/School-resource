var emptyObject={};	//빈 객체

var account = {
    owner : '홍길동',
    code : '1111', 
    balance : 350000,

    inquiry : function (){ return this.balance },
    deposit : function (money){ this.balance += money },
    withdraw : function(money){
                  this.balance -= money ;
                  return money; }
}

console.log(account.balance);
account.deposit(2000);
console.log(account["code"], account.inquiry());

