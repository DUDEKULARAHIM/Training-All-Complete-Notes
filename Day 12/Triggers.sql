use CTSDB

CREATE TRIGGER Emp_Ins_Trig ON Employee AFTER INSERT
AS
BEGIN
    DECLARE @ENAME VARCHAR(30)
    SELECT @ENAME=EmpName FROM INSERTED
    PRINT 'A record with emp name ' + @ENAME + ' inserted in Employee table'
END

INSERT into Employee values(110, 'Venkatesh', 33000, 10)

DROP TRIGGER Emp_Ins_Trig

CREATE TRIGGER Emp_Del_Trig ON Employee AFTER DELETE
AS
begin
  DECLARE @EID INT
  SELECT @EID=EmpId FROM deleted
  PRINT 'Employee with ID ' + CAST(@EID AS CHAR) + ' deleted'
end

delete from employee where empid=110

drop trigger Emp_Del_Trig

create TRIGGER Emp_Upd_Trig on Employee AFTER UPDATE
AS
BEGIN
    DECLARE @OLDNAME VARCHAR(30), @NEWNAME VARCHAR(30)
    SELECT @OLDNAME=EmpName FROM deleted
    SELECT @NEWNAME=EmpName FROM inserted
    PRINT 'Old name was ' + @OLDNAME
    PRINT 'New name is ' + @NEWNAME
END

SELECT * from Employee

UPDATE Employee SET EmpName = 'Ramesh Kumar' WHERE EmpId=101

create TRIGGER Tbl_Create_Trig on database FOR create_table
AS
BEGIN
    PRINT 'A table created in the CTSDB database'
END

create table Sample (ID INT)

create trigger Tbl_Drop_Trig on database for drop_table
AS
BEGIN
    PRINT 'You cannot drop tables in this database'
    ROLLBACK
END

drop table Sample
