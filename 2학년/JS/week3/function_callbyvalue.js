
function changeVal(primitive, obj)
{
    primitive += 100;
    obj.name = "Kim";
    obj.gender = "female";
}

var num = 100;
var person={
    name: 'Lee',
    gender: 'male'
};

console.log(num);    //100
console.log(person); //Object {name:'Lee', gender:'male'}
changeVal (num, person);

console.log(num);    //100
console.log(person); //Object {name:'Kim', gender:'female'} 