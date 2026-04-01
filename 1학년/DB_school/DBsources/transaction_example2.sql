use week4_test;

/*계좌 입금 트랜잭션*/
START TRANSACTION;
UPDATE 계좌 SET 잔액 = 잔액+5000 WHERE 계좌번호=200;
COMMIT;
SELECT * FROM 계좌;