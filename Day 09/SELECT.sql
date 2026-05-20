
USE CTSDB

SP_RENAME 'Department', 'Dept'

SP_RENAME 'Dept.DeptName', 'DepartmentName', 'COLUMN'

SELECT * FROM Employee WHERE EmpName LIKE 'S%'

SELECT * FROM Employee WHERE EmpName LIKE '___esh'

SELECT * FROM Employee where DeptNo IS NULL

SELECT * FROM Employee where DeptNo IS NOT NULL

SELECT * from Employee

UPDATE Employee SET DeptNo=20 WHERE EmpId=101
UPDATE Employee SET DeptNo=10 WHERE EmpId=102
UPDATE Employee SET DeptNo=20 WHERE EmpId=103
UPDATE Employee SET DeptNo=10 WHERE EmpId=104
INSERT into Employee VALUES(105, 'Syed', 32000, 10)

SELECT SUM(Salary) FROM Employee
SELECT SUM(Salary) "Total Salary" FROM Employee
SELECT DeptNo, SUM(salary) "Department Total Salary" FROM Employee GROUP BY DeptNo
SELECT COUNT(*) "Total Count" FROM Employee
SELECT DeptNo, COUNT(EmpId) "Dept Count" FROM Employee GROUP BY DeptNo
SELECT DeptNo, AVG(salary) "Department Total Salary" FROM Employee GROUP BY DeptNo 
    HAVING AVG(Salary) > 35000

-- Partial Rollback
BEGIN TRANSACTION
UPDATE Employee SET EmpName='KRISHNA' WHERE EmpId=102
SAVE TRANSACTION SP1
DELETE FROM Employee WHERE EmpId=102
ROLLBACK TRANSACTION SP1
COMMIT TRANSACTION

SELECT * from Employee
