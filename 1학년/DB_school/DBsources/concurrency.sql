SELECT * FROM db_test.계좌;

# 직렬스케줄  - 모순성 슬라이드 38 페이지
# X,Y 계좌를 3,000원으로 
INSERT INTO 계좌 VALUES (500, 3000, 'X');
INSERT INTO 계좌 VALUES (600, 3000, 'Y');
 
# T1->T2
# 트랜잭션 T1 
begin work;
select 잔액 from 계좌 where 계좌번호 = 500;
update 계좌 set 잔액=잔액+1000 where 계좌번호 = 500;
select sleep(20);
select 잔액 from 계좌 where 계좌번호 = 600;
update 계좌 set 잔액=잔액+1000 where 계좌번호 = 600;
commit;
# 트랜잭션 T2
begin work;
select 잔액 from 계좌 where 계좌번호 = 500;
update 계좌 set 잔액=잔액 * 0.5 where 계좌번호 = 500;
#select sleep(30);
select 잔액 from 계좌 where 계좌번호 = 600;
update 계좌 set 잔액= 잔액 * 0.5 where 계좌번호 = 600;
commit;
select * from 계좌;

# T2->T1
#트랜잭션 T2
begin work;
select 잔액 from 계좌 where 계좌번호 = 500;
update 계좌 set 잔액=잔액 * 0.5 where 계좌번호 = 500;
#select sleep(30);
select 잔액 from 계좌 where 계좌번호 = 600;
update 계좌 set 잔액= 잔액 * 0.5 where 계좌번호 = 600;
commit;
# 트랜잭션 T1 
begin work;
select 잔액 from 계좌 where 계좌번호 = 500;
update 계좌 set 잔액=잔액+1000 where 계좌번호 = 500;
#select sleep(15);
select 잔액 from 계좌 where 계좌번호 = 600;
update 계좌 set 잔액=잔액+1000 where 계좌번호 = 600;
commit;

select * from 계좌;



