DECLARE @NUM INT
SET @NUM = 5
SELECT @NUM

DECLARE @NUM INT
SET @NUM = 5
IF @NUM > 5
    PRINT 'Number is above 5'
ELSE
    PRINT 'Number is 5 or below 5'

USE CTSDB

DECLARE @SAL MONEY
SELECT @SAL=Salary FROM Employee WHERE EmpId=101
IF @SAL > 35000
    PRINT 'Salary is above 35000'
ELSE
    IF @SAL < 35000
        PRINT 'Salary less than 35000'
    ELSE
        PRINT 'Salary is 35000'

DECLARE @NUM INT, @I INT, @FACT BIGINT
SET @NUM = 5
SET @I = 1
SET @FACT = 1
WHILE @I <= @NUM
BEGIN
    SET @FACT = @FACT * @I
    SET @I = @I + 1
END
SELECT @FACT "Factorial"


