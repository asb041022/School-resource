var concat = print_str("여기","는","부천대","입니다");
console.log(concat);

function print_str() {
    var result_str = "";
    var a = arguments; //arguments = array
    var l = arguments.length;

    console.log(arguments);
    console.log(l);

    return result_str;

}


var a = 100;
var b = plusone(a);

console.log(a);

function plusone(num){
    num++;
}




