SELECT * FROM db_test.계좌;

use db_test;

start transaction;
UPDATE 계좌 SET 잔액 = 잔액 - 1000 WHERE 계좌번호 = 100;
UPDATE 계좌 SET 잔액 = 잔액 + 1000 WHERE 계좌번호 = 200;
#select sleep(30);
commit;
start transaction;
UPDATE 계좌 SET 잔액 = 잔액 - 2000 WHERE 계좌번호 = 300;
UPDATE 계좌 SET 잔액 = 잔액 + 2000 WHERE 계좌번호 = 400;
#select sleep(30);
commit;