use week4_test;

-- insert into values 문법-- 
select * from 고객;
select * from 고객 where 고객아이디='strawberry'; /*추가 되었는지 확인*/
delete from 고객 where 고객아이디='strawberry'; /*삭제*/
/* 1번 방법 */
insert into 고객 (고객아이디, 고객이름, 나이, 등급, 직업, 적립금)
values ('strawberry', '최유경', 30, 'vip', '공무원', 100);

/* 2번 방법 */
insert into 고객
values ('strawberry', '최유경', 30, 'vip', '공무원', 100);

/* 3번 방법 */
insert into 고객 (고객아이디, 나이, 고객이름, 등급, 직업, 적립금)
values ('strawberry', 30, '최유경', 'vip', '공무원', 100); /*속성 순서가 바뀌어도 문제 없음*/

/* 4번 방법 */
insert into 고객 (고객아이디, 고객이름, 나이, 등급, 적립금)
values ('strawberry', '최유경', 30, 'vip', 100); /*직업이 null값으로 뜸 => not null 체크가 안되어 있어서 = null값을 허용하기 때문에 에러가 안뜸*/

insert into 고객
values ('strawberry', '최유경', 30, 'vip', 100); /*이러면 속성은 6개인데 넣어주려는 값이 5개라서 오류가 뜸*/
insert into 고객
values ('strawberry', '최유경', 30, 'vip', NULL , 100); /*NULL값이라도 넣어줘야 오류가 생기지 않고 값이 원하는대로 들어감*/

-- create table 'week4_test','한빛제과' (
-- 	"제품명" VARCHAR (40) not null,
--     "재고량" int null,
--     "단가" int null,
-- primary key ("제품명"));

insert into 한빛제품(제품명, 재고량, 단가)
select 제품명, 재고량, 단가 from 제품
where 제조업체 = '한빛제과';
select * from 한빛제품;

-- 업데이트-- 
select * from 제품;
update 제품
set 제품명 = '통큰파이'
where 제품번호 = 'p03';

update 제품 set 단가 = 단가 * 1.1;

-- 검섹-- 
select * from 제품
where 제품명 = '매운쫄면' or 제품명 = '맛난초콜릿' or 제품명 = '통통우동';

select * from 제품
where 제품명 in ('매운쫄면', '맛난초콜릿', '통통우동');

select * from 주문 where 주문고객 in (select 고객아이디 from 고객 where 고객이름 = '정소화');
update 주문 set 수량 = 5
where 주문고객 in (select 고객아이디 from 고객 where 고객이름 = '정소화'); /*주문고객이 정소화인걸 찾아서 주문 수량을 5로 바꿔라*/

select 고객아이디 from 고객 where 고객이름 = '정소화';
select * from 주문 where 주문고객 in (select 고객아이디 from 고객 where 고객이름 = '정소화');

delete from 주문 where 주문고객 in (select 고객아이디 from 고객 where 고객이름 = '정소화');

select * from 주문 where 주문일자 = '2022-05-22';

-- view 생성-- 
create view 우수고객(고객아이디, 고객이름, 나이, 등급) as /*내가 원하는 이름으로 바꿀 수 있음 => 고객이름을 고객명으로 바꾸고 나이를 연세로 바꿔도 괜춘*/
select 고객아이디, 고객이름, 나이, 등급 /*원래 고객에 있던 애들을 들고와야함 => 속성명 바꾸면 안댐*/
from 고객 where 등급 = 'gold'
with check option;
select * from 우수고객;
-- view 삭제 -- 
drop view 우수고객;
-- 추가 되는지 확인 -- 
update 고객
set 등급 = 'gold' where 고객아이디 = 'banana'; 

-- view를 이용해 또다른 view 생성-- 
create view 성인우수고객 as
select 고객이름, 나이 from 우수고객 where 나이 >= 25;
select * from 성인우수고객;

select * from 제품;

-- group by-- 
select * from 주문;
select 주문고객,수량 from 주문;
select 주문고객,수량 from 주문 group by 주문고객;
/*에러 => 집계함수(max min count...)를 쓰든 해서 한줄로 만들어야함
주문고객에게서 수량값이 여러개가 뜨기 때문에 에러가 뜨는것*/
create view 고객별주문수 as
select 주문고객,count(수량) from 주문 group by 주문고객;

select * from 고객별주문수;
/*이번엔 이름이 지어지지 않아서 매번 주문고객 count(수량) 이라는 이름을 써야함
=> 편하게 이름을 지어주자*/
drop view 고객별주문수;

create view 고객별주문수(주문고객, 주문횟수) as
select 주문고객,count(수량) from 주문 group by 주문고객;

select * from 고객별주문수;

-- 제조업체 group by-- 
/* 1단계 */
select 제조업체, count(*) from 제품 group by 제조업체;
/* 2단계 */
create view 업체별제품수 as
select 제조업체, count(*) from 제품 group by 제조업체;
select * from 업체별제품수;
drop view 업체별제품수;
/* 3단계 */
create view 업체별제품수(제조업체, 제품수) as
select 제조업체, count(*) from 제품 group by 제조업체;
-- with check option 왜 이걸 넣으면 오류가 뜨냐-- 
select * from 업체별제품수;

-- view 활용 select 문-- 
select * from 우수고객 where 나이 >= 20;

-- view insert update delete 가능 조건-- 
create view 제품1 as 
select 제품번호, 재고량, 제조업체 from 제품;

select * from 제품;
select * from 제품1;

insert into 제품1 values ('p08', 1000,'신선식품');/*view에서와 view가 있던 테이블 둘다에서 생김 => 기존 테이블에서 변환되는거임, view가 바뀌는게 아님*/

delete from 제품1 where 제품번호 = 'p08'; /*view에서와 view가 있던 테이블 둘다에서 사라짐*/

-- alter table 'week4_Test'.'제품'
-- change column '단가' '단가' int not null;
-- 위에 alter 하고선 insert 하려하면 오류남
-- => 왜? : not null값을 포함하지 않기때문에 view에서 insert를 할 수 없게됨 

create view 제품2 as select 제품명, 재고량, 제조업체 from 제품;

select * from 제품2;





