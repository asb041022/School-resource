
function calculateArea(width, height) {
    var area = width * height;
    return area; // 단일 값의 반환
}
console.log(calculateArea(8, 5)); // 40

function getSize(width, height, depth) {
    var area = width * height;
    var volume = width * height * depth;
    return [area, volume]; // 복수 값의 반환
}

console.log('area is ' + getSize(3, 2, 3)[0]);   // area is 6
console.log('volume is ' + getSize(3, 2, 3)[1]); // volume is 18

