use week4_test;
drop table 계좌;

CREATE TABLE `week4_test`.`계좌` (
  `계좌번호` INT NOT NULL,
  `잔액` DECIMAL NULL,
  `고객이름` VARCHAR(20) NULL,
  PRIMARY KEY (`계좌번호`));
  
  INSERT INTO 계좌 VALUES (100, 10000, '성호');
  INSERT INTO 계좌 VALUES (200, 0, '은경');
  
select @@autocommit;   
SET autocommit = 0;

/*오류 발생 유도 (sleep 실행되는 사이에 작업관리자에서 강제종료 + 컴퓨터 관리 서비스 탭에서 다시 실행 후 확인)*/
START TRANSACTION;

UPDATE 계좌 SET 잔액= 잔액-5000 where 계좌번호=100;
SELECT * FROM 계좌;
SELECT sleep(30); /*mysql을 죽이기 위해 급격하게 세우기*/
-- UPDATE 계좌 SET 잔액 = 잔액+5000 WHERE 계좌번호=200;
-- SELECT * FROM 계좌;

# ROLLBACK;  /*끝이 rollback => 롤백 마무리이기 때문에 처음으로, 조건 미충족 혹은 오류 발생시 롤백*/
COMMIT; /*끝이 commit => 성공적으로 완료되었음을 개발자가 선언하는 연산*/
SELECT * FROM 계좌;

/*계좌 입금 트랜잭션*/
START TRANSACTION;
UPDATE 계좌 SET 잔액 = 잔액+5000 WHERE 계좌번호=200;
COMMIT;
