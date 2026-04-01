use week4_test;

SELECT * FROM 주문 where 주문.주문고객 = "banana";
select * from 제품 where 제품번호 = "p01" or 제품번호 = "p04" or 제품번호 = "p05";
select * from 주문, 제품 where 주문.주문고객 = 'banana'and 주문.주문제품 = 제품.제품번호;
select 제품, 제품명 from 제품.주문번호 where 주문.주문고객 = 'banana' and 제품.제품번호 = 주문.제품번호;

/* 1번 */ 
select 고객이름, 주문제품, 주문일자 from 주문, 고객 where 고객.고객아이디 = 주문.주문고객;
select 고객이름, 주문.주문제품, 주문.주문일자 from 주문, 고객 where 고객.나이 >= 30;
select c.고객이름, o.주문제품, o.주문일자 from 주문 o, 고객 c where 고객.나이 >= 30 and 고객.고객아이디 = 주문.주문고객;

/* 2번 */
select 고객이름, 주문제품 from 고객, 주문 where 고객.고객이름 = '고명석' and 고객.고객아이디 = 주문.주문고객;
select 고객이름, 주문제품, 제품명 from 고객, 주문, 제품
where 고객.고객이름 = '고명석' and 고객.고객아이디 = 주문.주문고객 and 주문.주문제품 = 제품.제품번호;
  

/* 3번 */
select 고객이름, 주문제품, 주문일자 from 주문, 고객 where 고객.고객아이디 = 주문.주문고객;
select 고객이름, 주문제품, 주문일자 from 고객 inner join 주문 on 고객.고객아이디 = 주문.주문고객;
select 고객이름, 주문제품, 주문일자 from 고객 left outer join 주문 on 고객.고객아이디 = 주문.주문고객; /*왼쪽(고객)을 무조건 다 출력시킴 => 오른쪽에 값이 없으면> null*/
select 고객이름, 주문제품, 주문일자 from 주문 right outer join 고객 on 고객.고객아이디 = 주문.주문고객; /*위와 같은 결과*/

select 제조업체 from 제품 where 제품명 = '달콤비스킷';
select 제품명, 단가 from 제품 where 제조업체 = ('한빛제과');
select 제품명, 단가 from 제품 where 제조업체 = (select 제조업체 from 제품 where 제품명 = '달콤비스킷'); -- 부속질의  -- 

/* 4번 */
select max(적립금) from 고객;
select 고객이름, 적립금 from 고객 where 적립금 = (select max(적립금) from 고객);

select 주문제품 from 주문 where 주문고객 = 'banana';
select  제품명, 제조업체 from 제품 where 제품번호 in (select 주문제품 from 주문 where 주문고객 = 'banana'); /*아래와 같은 결과이지만 서로 다른 문법*/
select  제품명, 제조업체 from 제품,주문 where 제품.제품번호 = 주문.주문제품 and 주문.주문고객 = 'banana';

/* 5번 */
select 주문제품, 주문고객 from 주문 where 주문고객 != 'banana';
select  제품명, 제조업체 from 제품 where 제품번호 not in (select 주문제품 from 주문 where 주문고객 = 'banana');
select 제품명, 제조업체 from 제품 where 제품번호 in (select 주문제품 from 주문 where 주문고객 != 'banana'); /*왜 다르게 나올까?*/

/* 6번 */
-- ALL 문법 --
select 제조업체,단가 from 제품 where 제조업체 = "대한식품";
select 제품명, 단가, 제조업체 from 제품 where 단가 > 4500 ; /*데이터가 2개밖에 없어서 가능한 코드임*/
select 제품명, 단가, 제조업체 from 제품 where 단가 > all (select 단가 from 제품 where 제조업체 = "대한식품");

select 주문고객, 고객이름 from 주문, 고객 where 주문일자 = "2022-03-15" and 주문.주문고객 = 고객.고객아이디;
select 고객이름 from 고객 where exists (select 주문고객, 고객이름 from 주문, 고객 where 주문일자 = "2022-03-15" and 주문.주문고객 = 고객.고객아이디);

/* 7번 */
-- 7-1번 --
select 제품명, 단가 from 제품 where 단가 > 2000;
select 주문일자, 주문고객, 제품명, 수량, 단가 from 주문, 제품 where 주문.주문제품 = 제품.제품번호 and 제품.단가 > 2000;
select 주문일자, 주문고객, 제품명, 수량, 단가 as 고객별매출액 from 주문, 제품 where 주문제품 in (select 제품번호 from 제품 where 단가 > 2000); -- 왜 두번씩 나올까? --


-- 7-2번 --
select 주문일자, 고객이름, 제품명, 수량, 단가 from 주문, 제품, 고객 where 주문.주문제품 = 제품.제품번호 and 제품.단가 > 2000 and 주문.주문고객 = 고객.고객아이디;
select 주문일자, 고객이름, 제품명, 수량, 단가 from 주문
join 제품 on 주문.주문제품 = 제품.제품번호
join 고객 on 주문.주문고객 = 고객.고객아이디
where 제품.단가 > 2000;

-- 7-3번 --
select 주문일자, 고객이름, 제품명, 수량*단가 as 고객별매출액 from 고객, 주문, 제품 where 고객.고객아이디 = 주문.주문고객 and 주문.주문제품 = 제품.제품번호 and 제품.단가 > 2000;
select 주문.주문일자, 고객.고객이름, SUM(제품.단가 * 주문.수량) as 고객별매출액 from 주문
join 제품 on 주문.주문제품 = 제품.제품번호
join 고객 on 주문.주문고객 = 고객.고객아이디
where 제품.단가 > 2000 group by 주문.주문일자, 고객.고객이름;

-- 7-4번 --
select 고객아이디, 제품명, 단가 from 고객, 제품 where 단가 > 2000;
select distinct 고객이름 from 고객, 제품, 주문 where 고객.고객아이디 = 주문.주문고객 and 제품.단가 > 2000;
select distinct 고객이름 from 고객, 제품, 주문 where 고객아이디 not in (select 주문고객 from 주문, 제품 where 제품.단가 > 2000);
select distinct 고객.고객이름 from 고객
where 고객.고객아이디 not in (select distinct 주문.주문고객 from 주문 join 제품 on 주문.주문제품 = 제품.제품번호 where 제품.단가 > 2000);

-- select distinct * from 제품, 주문, 고객 where 제품.제품번호 = 주문.주문제품 and 주문.주문고객 = 고객.고객아이디;
-- select 고객이름, 제품명, 단가 from 고객, 주문, 제품 where 주문.주문고객 = 고객.고객이름 and 고객이름 = '오형준';