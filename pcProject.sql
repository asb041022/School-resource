WHENEVER SQLERROR CONTINUE;

DROP TABLE Client;             --사용자
DROP TABLE Seat;               --좌석 (고유 정보)
DROP TABLE Seat_State;         --좌석 상태 (이용시 user FK 할당)
DROP TABLE Seat_log;           --좌석 사용 로그
DROP TABLE Product;            --상품
DROP TABLE Sell;               --판매
DROP TABLE Sell_Detail;        --판매 내역
DROP TABLE Payment;            --구매 내역
DROP TABLE Time_Charge;        --시간충전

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

CREATE TABLE Seat (
    seat_number NUMBER PRIMARY KEY
);

CREATE TABLE Seat_State (
    seat_number NUMBER,
    client_id VARCHAR2(50),
    start_time TIMESTAMP,
    end_time TIMESTAMP,
    PRIMARY KEY (seat_number, client_id),
    FOREIGN KEY (seat_number) REFERENCES Seat(seat_number) ON DELETE CASCADE,
    FOREIGN KEY (client_id) REFERENCES Client(client_id) ON DELETE CASCADE
);

CREATE TABLE Seat_log (
    seat_log_id NUMBER PRIMARY KEY,
    client_id VARCHAR2(50) NULL,
    seat_number NUMBER,
    start_time TIMESTAMP NOT NULL,
    end_time TIMESTAMP NOT NULL,
    FOREIGN KEY (client_id) REFERENCES Client(client_id),
    FOREIGN KEY (seat_number) REFERENCES Seat(seat_number)
);

CREATE TABLE Product (
    product_id NUMBER PRIMARY KEY,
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

CREATE TABLE Payment (
    client_id VARCHAR2(50),
    sell_id NUMBER,
    seat_log_id NUMBER,
    PRIMARY KEY (client_id, sell_id),
    FOREIGN KEY (client_id) REFERENCES Client(client_id),
    FOREIGN KEY (sell_id) REFERENCES Sell(sell_id),
    FOREIGN KEY (seat_log_id) REFERENCES Seat_log(seat_log_id)
);

CREATE TABLE Time_Charge (
    charge_id NUMBER PRIMARY KEY,
    client_id VARCHAR2(50),
    charge_time NUMBER,
    charge_date DATE,
    FOREIGN KEY (client_id) REFERENCES Client(client_id)
);
