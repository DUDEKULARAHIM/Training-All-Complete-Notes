
USE CTSDB

CREATE VIEW VEmp1 AS SELECT * FROM Employee WHERE DeptNo=10

SELECT * FROM VEmp1

create VIEW VEmp2 as SELECT EmpId, EmpName FROM Employee

SELECT * from VEmp2

CREATE VIEW AS SELECT EmpId, EmpName, Salary, Salary * 0.25 "HRA" FROM Employee

SELECT * FROM VEmp3

USE CTSBankDB

CREATE VIEW VBank as SELECT A.AccountNumber, CustomerName, TransactionId, TransactionDate, Amount
FROM SBAccount A JOIN SBTransaction T ON A.AccountNumber = T.AccountNumber
WHERE TransactionType='D'

SELECT * FROM VBank

CREATE VIEW VEmp4(EId, EName, Sal, DNo) AS SELECT * FROM Employee

SELECT * FROM VEmp4

CREATE VIEW VEmp5 AS SELECT * FROM VEmp4 WHERE DNo=20

SELECT * FROM VEmp5

INSERT INTO VEmp2 VALUES(108, 'Karthik') -- Error because Salary is NOT NULL

CREATE SYNONYM EMPL for Employee

SELECT * from EMPL
