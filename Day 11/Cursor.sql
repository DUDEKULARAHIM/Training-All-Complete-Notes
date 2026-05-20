USE CTSDB

DECLARE @SAL MONEY
DECLARE Emp_Cursor CURSOR FOR SELECT Salary FROM Employee
OPEN Emp_Cursor
WHILE @@FETCH_STATUS = 0
BEGIN
    FETCH NEXT FROM Emp_Cursor INTO @SAL
    Select @SAL 'Salary'
    IF @SAL > 35000
        PRINT 'Salary is above 35000'
    ELSE
        IF @SAL < 35000
            PRINT 'Salary less than 35000'
        ELSE
            PRINT 'Salary is 35000'
END
CLOSE Emp_Cursor
DEALLOCATE Emp_Cursor
