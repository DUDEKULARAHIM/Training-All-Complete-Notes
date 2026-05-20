USE CTSBankDB

-- Display a/c #, name, tran id, date, amt and tran type
SELECT SBAccount.AccountNumber, CustomerName, TransactionId, TransactionDate, Amount, TransactionType
FROM SBAccount JOIN SBTransaction ON SBAccount.AccountNumber = SBTransaction.AccountNumber
-- OR
SELECT A.AccountNumber, CustomerName, TransactionId, TransactionDate, Amount, TransactionType
FROM SBAccount A JOIN SBTransaction T ON A.AccountNumber = T.AccountNumber

-- Display a/c #, name, address, tran id, date only for deposits
SELECT SBAccount.AccountNumber, CustomerName, TransactionId, TransactionDate, Amount
FROM SBAccount JOIN SBTransaction ON SBAccount.AccountNumber = SBTransaction.AccountNumber
WHERE TransactionType='D'
-- OR
SELECT A.AccountNumber, CustomerName, TransactionId, TransactionDate, Amount
FROM SBAccount A JOIN SBTransaction T ON A.AccountNumber = T.AccountNumber
WHERE TransactionType='D'

SELECT * FROM SBAccount
SELECT * FROM SBTransaction
INSERT INTO SBAccount VALUES('23456', 'Afzal', 'Siruseri', 0)

SELECT A.AccountNumber, CustomerName, TransactionId, TransactionDate, Amount
FROM SBAccount A LEFT OUTER JOIN SBTransaction T ON A.AccountNumber = T.AccountNumber
-- OR
SELECT A.AccountNumber, CustomerName, TransactionId, TransactionDate, Amount
FROM SBTransaction T RIGHT OUTER JOIN SBAccount A ON A.AccountNumber = T.AccountNumber

CREATE TABLE Emp (
    EmpId INT PRIMARY KEY,
    EmpName VARCHAR(30) NOT NULL,
    MgrId INT REFERENCES Emp(EmpId)
)

INSERT INTO Emp VALUES (101, 'A', NULL)
INSERT INTO Emp VALUES (102, 'B', 101)
INSERT INTO Emp VALUES (103, 'C', 101)
INSERT INTO Emp VALUES (104, 'D', 102)
INSERT INTO Emp VALUES (105, 'E', 102)
INSERT INTO Emp VALUES (106, 'F', 102)
INSERT INTO Emp VALUES (107, 'G', 103)
INSERT INTO Emp VALUES (108, 'H', 103)

SELECT * FROM Emp

SELECT X.EmpName "EmpName", Y.EmpName "MgrName" FROM Emp X JOIN Emp Y
ON X.MgrId = Y.EmpId

SELECT X.EmpName "EmpName", Y.EmpName "MgrName" FROM Emp X LEFT OUTER JOIN Emp Y
ON X.MgrId = Y.EmpId
