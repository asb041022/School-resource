select * from Client;
select * from PC;
select * from PC_State;
select * from PC_log;
select * from Product;
select * from Sell;
select * from Sell_detail;

--Client Table
select * from Client;

INSERT INTO Client (client_id, client_name, client_pw, client_birth, client_phone_num, client_email, client_age_verification, client_note) 
VALUES ('C001', '홍길동', 'password123', 19900101, '010-1234-5678', 'hong@example.com', 'Y', '상세 고객 정보 없음');
INSERT INTO Client (client_id, client_name, client_pw, client_birth, client_phone_num, client_email, client_age_verification, client_note) 
VALUES ('C002', '김철수', 'password456', 19951215, '010-8765-4321', 'kim@example.com', 'Y', 'VIP 고객');
INSERT INTO Client (client_id, client_name, client_pw, client_birth, client_phone_num, client_email, client_age_verification, client_note) 
VALUES ('C003', '이영희', 'password789', 20001010, '010-1357-2468', 'lee@example.com', 'Y', '단골 손님');
INSERT INTO Client (client_id, client_name, client_pw, client_birth, client_phone_num, client_email, client_age_verification, client_note) 
VALUES ('C004', '박민수', 'password101', 19920520, '010-2468-1357', 'park@example.com', 'Y', '정기 이용 고객');
INSERT INTO Client (client_id, client_name, client_pw, client_birth, client_phone_num, client_email, client_age_verification, client_note) 
VALUES ('C005', '정지은', 'password202', 19980615, '010-3698-7412', 'jeong@example.com', 'Y', '초보 고객');
INSERT INTO Client (client_id, client_name, client_pw, client_birth, client_phone_num, client_email, client_age_verification, client_note) 
VALUES ('C006', '강유나', 'password303', 19930330, '010-2584-9637', 'kang@example.com', 'Y', '첫 방문');

--PC Table
select * from PC;

INSERT INTO PC (pc_number) 
VALUES (1);
INSERT INTO PC (pc_number) 
VALUES (2);
INSERT INTO PC (pc_number) 
VALUES (3);
INSERT INTO PC (pc_number) 
VALUES (4);
INSERT INTO PC (pc_number) 
VALUES (5);
INSERT INTO PC (pc_number) 
VALUES (6);
INSERT INTO PC (pc_number) 
VALUES (7);
INSERT INTO PC (pc_number) 
VALUES (8);
INSERT INTO PC (pc_number) 
VALUES (9);
INSERT INTO PC (pc_number) 
VALUES (10);
INSERT INTO PC (pc_number) 
VALUES (11);
INSERT INTO PC (pc_number) 
VALUES (12);
INSERT INTO PC (pc_number) 
VALUES (13);
INSERT INTO PC (pc_number) 
VALUES (14);
INSERT INTO PC (pc_number) 
VALUES (15);

--PC_state Table
select * from PC_State;

INSERT INTO PC_State (pc_number, client_id, start_time, end_time) 
VALUES (1, 'C001', TO_TIMESTAMP('2024-12-12 16:00:00', 'YYYY-MM-DD HH24:MI:SS'));

--PC_log Table
select * from PC_log;

INSERT INTO PC_log (pc_log_id, client_id, pc_number, start_time, end_time) 
VALUES (1, 'C001', 1, TO_TIMESTAMP('2024-11-13 10:00:00', 'YYYY-MM-DD HH24:MI:SS'), TO_TIMESTAMP('2024-11-13 12:00:00', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO PC_log (pc_log_id, client_id, pc_number, start_time, end_time) 
VALUES (2, 'C002', 2, TO_TIMESTAMP('2024-11-13 09:30:00', 'YYYY-MM-DD HH24:MI:SS'), TO_TIMESTAMP('2024-11-13 11:30:00', 'YYYY-MM-DD HH24:MI:SS'));

--Product Table
select * from Product;

INSERT INTO Product (product_id, product_category, product_name, product_description, product_selling, product_price) 
VALUES (1, '식사', '묵은지 삼겹 볶음밥', '', 'Y', 7500);
INSERT INTO Product (product_id, product_category, product_name, product_description, product_selling, product_price) 
VALUES (2, '음료', '제로콜라', '음료 판매 1위', 'Y', 2000);
INSERT INTO Product (product_id, product_category, product_name, product_description, product_selling, product_price) 
VALUES (3, '분식', '팝감볼', '팝콘치킨과 감자볼', 'N', 4500);
INSERT INTO Product (product_id, product_category, product_name, product_description, product_selling, product_price) 
VALUES (4, '과자', '오감자', 'Oh~ gamja', 'Y', 2000);
INSERT INTO Product (product_id, product_category, product_name, product_description, product_selling, product_price) 
VALUES (5, '분식', '마약핫도그', '존맛탱', 'Y', 5000);
INSERT INTO Product (product_id, product_category, product_name, product_description, product_selling, product_price) 
VALUES (6, '음료', '아메리카노', '유사 카페 수준으로 맛있어요', 'Y', 2000);
INSERT INTO Product (product_id, product_category, product_name, product_description, product_selling, product_price) 
VALUES (7, '기타', '추워요', '문의', 'Y', 0);

--Sell Table
select * from Sell;

INSERT INTO Sell (sell_id, client_id, sell_date) 
VALUES (1, 'C001', TO_TIMESTAMP('2024-11-13 10:15:00', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO Sell (sell_id, client_id, sell_date) 
VALUES (2, 'C002', TO_TIMESTAMP('2024-11-13 09:45:00', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO Sell (sell_id, client_id, sell_date) 
VALUES (3, 'C003', TO_TIMESTAMP('2024-11-13 14:30:00', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO Sell (sell_id, client_id, sell_date) 
VALUES (4, 'C004', TO_TIMESTAMP('2024-11-13 16:10:00', 'YYYY-MM-DD HH24:MI:SS'));

--Sell_Detail Table, 내용이 있으면 시퀀스에서 에러가 발생해 내용을 삽입하지 않았음
select * from Sell_Detail;
/*
INSERT INTO Sell_Detail (sell_id, detail_id, client_id, product_id, sell_quantity, sell_amount) 
VALUES (1, 1, 'C001', 1, 1, 1000);
INSERT INTO Sell_Detail (sell_id, detail_id, client_id, product_id, sell_quantity, sell_amount) 
VALUES (2, 1, 'C002', 2, 2, 4000);
INSERT INTO Sell_Detail (sell_id, detail_id, client_id, product_id, sell_quantity, sell_amount) 
VALUES (3, 1, 'C003', 3, 1, 12000);
INSERT INTO Sell_Detail (sell_id, detail_id, client_id, product_id, sell_quantity, sell_amount) 
VALUES (4, 1, 'C004', 4, 3, 4500);
*/