use week4_test;

-- WHERE 검색 맛보기-- 
SELECT 고객아이디, 고객이름, 나이, 등급, 직업, 적립금 FROM 고객;
SELECT 제품번호, 제품명, 재고량, 단가*500 AS 인상단가, 제조업체 FROM 제품
WHERE 제조업체 LIKE "민%";
SELECT 제조업체 FROM 제품;

-- SELECT문 WHERE 검색 실습-- 
SELECT 제품명, 재고량, 단가
FROM 제품
WHERE 제조업체="한빛제과";

SELECT 주문제품, 수량, 주문일자
FROM 주문
WHERE 주문고객 = 'apple' AND 수량 >= 15;

SELECT 주문제품, 수량, 주문일자
FROM 주문
WHERE 주문고객 = 'apple' OR 수량 >= 15;

SELECT 제품명, 단가, 제조업체
FROM 제품
WHERE 단가 >= 2000 AND 단가 <= 3000;

-- NULL값 찾는법이라 해야하나?-- 
SELECT *
FROM 고객
WHERE 나이 IS NOT NULL;

SELECT *
FROM 고객
WHERE 나이 IS NULL;

-- SELECT문 LIKE 검색 실습-- 
SELECT 고객이름, 나이, 등급, 적립금
FROM 고객
WHERE 고객이름 LIKE '김%';

SELECT 고객아이디, 고객이름, 등급
FROM 고객
WHERE 고객아이디 LIKE '_____';

SELECT *
FROM 고객
WHERE 고객이름 LIKE '김%';

-- 오름차순 내림차순으로 세우기-- 
SELECT *
FROM 고객
ORDER BY 고객이름 ASC;

SELECT *
FROM 고객
ORDER BY 고객이름 DESC;

-- SELECT문 ORDER BY 실습--
SELECT 고객이름, 등급, 나이
FROM 고객
ORDER BY 나이 DESC;

SELECT 주문고객, 주문제품, 수량, 주문일자
FROM 주문
WHERE 수량 >= 10
ORDER BY 주문제품 ASC, 수량 DESC;

SELECT 단가
FROM 제품;

SELECT AVG(단가)
FROM 제품;

-- 카운트 값 비교 (NULL값에 따라 다르게 나옴)-- 
SELECT COUNT(단가)
FROM 제품;

SELECT *
FROM 고객;

SELECT COUNT(*)
FROM 고객;

SELECT COUNT(고객이름)
FROM 고객; 

SELECT COUNT(나이)
FROM 고객;

-- SELECT문 집계함수 실습-- 

SELECT AVG(단가)
FROM 제품;

SELECT SUM(재고량) AS '재고량 합계'
FROM 제품
WHERE 제조업체='한빛제과';

-- 그룹별 검색-- 
SELECT SUM(수량) FROM 주문 WHERE 주문제품 = 'P03';
SELECT SUM(수량) FROM 주문 WHERE 주문제품 = 'P02';
SELECT SUM(수량) FROM 주문 WHERE 주문제품 = 'P01';

SELECT 주문제품, SUM(수량) FROM 주문 GROUP BY 주문제품 HAVING SUM(수량) > 30;
SELECT 주문제품, COUNT(수량) FROM 주문 GROUP BY 주문제품 HAVING SUM(수량) > 30;

-- SELECT문 그룹별 검색 실습-- 
SELECT 제조업체, COUNT(*) AS 제품수, max(단가) AS 최고가
FROM 제품
GROUP BY 제조업체 HAVING COUNT(*) >= 3;

SELECT 등급, COUNT(*) AS 고객수, AVG(적립금) AS 평균적립금
FROM 고객
GROUP BY 등급 HAVING AVG(적립금) >= 1000;

SELECT 주문제품, 주문고객, SUM(수량) AS 총주문수량
FROM 주문
GROUP BY 주문제품, 주문고객
ORDER BY 주문제품;