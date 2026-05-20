USE CTSDB

SELECT * from Employee

INSERT INTO Employee VALUES(107, 'Veda', 32000, 30)
INSERT INTO Employee VALUES(106, 'Deva', 32000, 30)

SELECT * FROM Employee WHERE EmpId=103  -- Binary Search

SELECT * from Employee WHERE EmpName='Suresh' -- Sequential search

CREATE INDEX EName_IDX ON Employee(EmpName)

SELECT * from Employee WHERE EmpName='Suresh' -- Binary search

DROP INDEX Employee.EName_IDX

CREATE INDEX EName_IDX ON Employee(FirstName, LastName)