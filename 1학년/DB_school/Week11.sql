use week4_test;

-- Base
DELIMITER $$
create procedure GetAllProducts()
begin
	Select * from 제품; -- 여기서 멈추지 않게 해주는게 delimiter
end $$

DELIMITER ;

CALL GetAllProducts(); -- 저장된 프로시저 소환술 --
drop procedure GetAllProducts; -- 프로시저 암살 옵션 : [if exist]--

-- 고객 아이디로 검색하기
DELIMITER $$

create procedure GetOrdersListByUser( in customerID Varchar(255) )
Begin
	select * from 주문 where 주문고객 = customerID;
End $$

DELIMITER ;

call GetOrdersListByUser('banana');
drop procedure GetOrderListByUser;


DELIMITER $$

create procedure GetTotalOrdersByUser(
	in customerID Varchar(255), -- INPUT 느낌 / custmoer ID 매개변수 + 조건
    out total int -- OUTPUT 느낌 / 출력시 total 매개변수 + 조건
)
Begin
	select count(*) into total from 주문 where 주문고객 = customerID;
    -- 검색한 주문 고객의 주문 횟수를 total값에 할당시키고 그걸 출력하는거임
End $$

DELIMITER ;

call GetTotalOrdersByUser('banana', @myvar);
select @myvar as 주문횟수; -- 거지같은 이름 바꾸기

-- 실습문제 1
DELIMITER $$

create procedure GetCustomerLevel(
	in customerID Varchar(225), -- INPUT 느낌 / custmoer ID 매개변수 + 조건
    out customerLevel Varchar(20) -- OUTPUT 느낌 / 출력시 total 매개변수 + 조건
)
Begin
		declare deposit int default 0;
        select 적립금 into deposit from 고객 where 고객아이디 = customerID;
        
        if deposit > 3000 then
			set customerLevel = 'PLATINUM';
		else
			set customerLevel = 'BASIC';
		End if;
End $$

DELIMITER ;

call GetCustomerLevel('banana', @level);
select @level as 등급; -- 거지같은 이름 바꾸기

-- 실습 2

	-- 1. 테이블 생성
create table 탈퇴고객 (
	고객아이디	varchar(20) NOT NULL,
    고객이름	varchar(10) NOT NULL,
    탈퇴일자	datetime,
    primary key (고객아이디)
);

	-- 2. 트리거 생성
DELIMITER $$

create trigger BackupCustomer
Before Delete 			-- 삭제하기전에 자동으로 실행할거야
on 고객 for each row		-- 고객의 각 한 줄에서부터 가져올거야
Begin
	insert into 탈퇴고객 (고객아이디, 고객이름, 탈퇴일자) values (OLD.고객아이디, OLD.고객이름, now());
End $$

DELIMITER ;

	-- 3. 실험 (값 넣고 삭제해보기)
insert into 고객 values('pineapple', '김부천', 24, 'gold', '학생', 0);
insert into 고객 values('grapefruite', '김부천', 24, 'gold', '학생', 0);
select * from 고객 where 고객이름 = '김부천';
delete from 고객 where 고객아이디='pineapple';
delete from 고객 where 고객아이디='grapefruite';
select * from 탈퇴고객;

