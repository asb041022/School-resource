create database week8_HW;
use week8_HW;

create table 학생 (
	학번     int    NOT NULL,
    학생이름  VARCHAR(10)    NOT NULL,
    나이     INT,
    학년     INT,
    PRIMARY KEY(학번)
);

Insert into 학생 values (2333001, '안새빈', 20, 1);
Insert into 학생 values (202321908, '김태현', 20, 1);
Insert into 학생 values (202321907, '김준호', 20, 1);
Insert into 학생 values (202321906, '김유진', 20, 1);
Insert into 학생 values (202321901, '고병찬', 20, 1);
Insert into 학생 values (202323912, '성승윤', 20, 1);

Insert into 학생 values (2033011, '김새로이', 24, 2);
Insert into 학생 values (202221907, '김준형', 21, 2);
Insert into 학생 values (202221906, '안유진', 21, 2);
Insert into 학생 values (202210781, '성승현', 22, 2);
Insert into 학생 values (201921906, '이수지', 21, 2);

Insert into 학생 values (1932981, '계란말이', 23, 3);
Insert into 학생 values (201921907, '박준희', 24, 3);
Insert into 학생 values (202021907, '고등어', 23, 3);
Insert into 학생 values (202021906, '김말이', 23, 3);
Insert into 학생 values (202010781, '떡볶이', 23, 3);

Insert into 학생 values (1835050, '김환', 30, 4);
Insert into 학생 values (202110781, '박현지', 25, 4);
Insert into 학생 values (201921927, '김은별', 24, 4);
Insert into 학생 values (201921907, '김민철', 23, 4);
Insert into 학생 values (201921906, '주형민', 23, 4);
