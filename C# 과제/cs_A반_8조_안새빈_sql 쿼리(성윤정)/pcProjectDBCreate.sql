WHENEVER SQLERROR CONTINUE;

DROP TABLE Client;             --사용자
DROP TABLE PC;               --좌석 (고유 정보)
DROP TABLE PC_State;         --좌석 상태 (이용시 user FK 할당)
DROP TABLE PC_log;           --좌석 사용 로그
DROP TABLE Product;            --상품
DROP TABLE Sell;               --판매
DROP TABLE Sell_Detail;        --판매 내역


CREATE TABLE Client (
    client_id VARCHAR2(50) PRIMARY KEY,
    client_name VARCHAR2(50),
    client_pw VARCHAR2(255),
    client_birth NUMBER,
    client_phone_num VARCHAR2(255) NULL,
    client_email VARCHAR2(255) NULL,
    client_age_verification CHAR(1),
    client_note VARCHAR2(255) NULL
);

CREATE TABLE PC (
    pc_number NUMBER PRIMARY KEY
);

CREATE TABLE PC_State (
    pc_number NUMBER,
    client_id VARCHAR2(50),
    start_time TIMESTAMP,
    end_time TIMESTAMP,
    PRIMARY KEY (pc_number, client_id),
    FOREIGN KEY (pc_number) REFERENCES PC(pc_number) ON DELETE CASCADE,
    FOREIGN KEY (client_id) REFERENCES Client(client_id) ON DELETE CASCADE
);

CREATE TABLE PC_log (
    pc_log_id NUMBER PRIMARY KEY,
    client_id VARCHAR2(50) NOT NULL,
    pc_number NUMBER,
    start_time TIMESTAMP NOT NULL,
    end_time TIMESTAMP NOT NULL,
    FOREIGN KEY (client_id) REFERENCES Client(client_id),
    FOREIGN KEY (pc_number) REFERENCES PC(pc_number)
);

CREATE TABLE Product (
    product_id NUMBER PRIMARY KEY,
    product_category VARCHAR2(100) Not Null,
    product_name VARCHAR2(100),
    product_description VARCHAR2(255) NULL,
    product_selling CHAR(1),
    product_price NUMBER
);

CREATE TABLE Sell (
    sell_id NUMBER PRIMARY KEY,
    client_id VARCHAR2(50),
    sell_date TIMESTAMP,
    FOREIGN KEY (client_id) REFERENCES Client(client_id)
);

CREATE TABLE Sell_Detail (
    sell_id NUMBER,
    detail_id NUMBER,
    client_id VARCHAR2(50),
    product_id NUMBER,
    sell_quantity NUMBER,
    sell_amount NUMBER,
    PRIMARY KEY (sell_id, detail_id),
    FOREIGN KEY (sell_id) REFERENCES Sell(sell_id),
    FOREIGN KEY (client_id) REFERENCES Client(client_id),
    FOREIGN KEY (product_id) REFERENCES Product(product_id)
);


-- Sell ID 시퀀스
CREATE SEQUENCE seq_sell_id
    START WITH 1
    INCREMENT BY 1
    MAXVALUE 999
    NOCYCLE;

-- Detail ID 시퀀스
CREATE SEQUENCE seq_detail_id
    START WITH 1
    INCREMENT BY 1
    MAXVALUE 999
    NOCYCLE;

CREATE SEQUENCE seq_product_id
    START WITH 8      -- 시작 값
    INCREMENT BY 1    -- 증가 값
    NOCACHE           -- 캐시하지 않고 매번 새로 값 생성
    NOCYCLE;          -- 최대 값에 도달해도 시퀀스가 반복되지 않도록 설정

-- 트리거 생성 (INSERT시 product_id 값을 자동으로 생성하도록)
CREATE OR REPLACE TRIGGER Product_id_trigger
    BEFORE INSERT ON Product
    FOR EACH ROW
    BEGIN
        IF :NEW.product_id IS NULL THEN
            SELECT seq_product_id.NEXTVAL
            INTO :NEW.product_id
            FROM dual;
        END IF;
    END;
/