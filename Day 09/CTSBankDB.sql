CREATE DATABASE CTSBankDB

USE CTSBankDB

CREATE TABLE SBAccount (
    AccountNumber CHAR(5) PRIMARY KEY,
    CustomerName VARCHAR(30) NOT NULL,
    CustomerAddress VARCHAR(50),
    CurrentBalance MONEY
)

CREATE TABLE SBTransaction (
    TransactionId INT IDENTITY PRIMARY KEY,
    TransactionDate DATETIME,
    AccountNumber CHAR(5) REFERENCES SBAccount,
    Amount MONEY,
    TransactionType CHAR(1) CHECK (TransactionType IN ('D', 'W'))
) 

-- Create a new account
INSERT INTO SBAccount VALUES ('12345', 'Ramesh', 'Chennai', 0)

-- Deposit Rs.5000/-
BEGIN TRANSACTION
INSERT INTO SBTransaction VALUES(GETDATE(), '12345', 5000, 'D')
UPDATE SBAccount SET CurrentBalance=CurrentBalance+5000 WHERE AccountNumber='12345'
COMMIT TRANSACTION

SELECT * from SBAccount
SELECT * FROM SBTransaction

-- Withdraw Rs.3000/-
INSERT INTO SBTransaction VALUES(GETDATE(), '12345', 3000, 'W')
UPDATE SBAccount SET CurrentBalance=CurrentBalance-3000 WHERE AccountNumber='12345'

INSERT INTO SBTransaction VALUES(GETDATE(), '23456', 3000, 'W') -- Error
DELETE FROM SBAccount WHERE AccountNumber='12345'   -- Error
UPDATE SBAccount SET AccountNumber='23456' WHERE AccountNumber='12345'  -- Error

SP_HELP SBAccount


