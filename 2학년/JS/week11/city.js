myQuery = function(selector){
    return new foo(selector);
}

function foo(selector){
    this.nodes = document.querySelectorAll(selector); //node list return
    this.class = function(val){
        for (let x=0; x < this.nodes.length; x++){
            this.nodes[x].className = val;
        }
        return this;
    }
    this.html = function(val){
        for (let x=0; x < this.nodes.length; x++){
            this.nodes[x].innerHTML = val;
        }
        return this;
    }
}

window.myQuery = window.$ = myQuery; //myQuery와 $라는 메서드를 만들로 myQuery라는 함수를 넣었어요
//myQuery 만 쓰면 함수 자체 리턴 //myquery()로 쓰면 함수의 결과값 리턴


