use CTSInstituteDB

INSERT into Course VALUES(101, 'C#.NET', 20)
INSERT into Batch VALUES(201, 101, '2026-02-02', '2026-02-27')
INSERT into Student VALUES(501, 'Ramesh', 201, 3000)
INSERT into Batch VALUES(202, 101, '2026-02-02', '2026-02-27')

-- Display BatchId, Course Id, Start date, end date for the course 'C#.NET'
SELECT CourseId FROM Course WHERE CourseTitle = 'C#.NET'
SELECT * FROM Batch WHERE CourseId = 101
-- Subquery
SELECT * FROM Batch WHERE CourseId = (SELECT CourseId FROM Course WHERE CourseTitle = 'C#.NET')
-- Join
SELECT BatchId, C.CourseId, StartDate, EndDate FROM Batch B JOIN Course C ON C.CourseId = B.CourseId WHERE CourseTitle = 'C#.NET'

-- Display Roll no, student name, batch id, total fee for the course id 101
select BatchId From Batch WHERE CourseId=101
SELECT * from Student WHERE BatchId IN (201, 202)
-- Subquery
SELECT * from Student WHERE BatchId IN (select BatchId From Batch WHERE CourseId=101)
-- OR
SELECT * from Student WHERE BatchId =ANY (select BatchId From Batch WHERE CourseId=101)

-- Display Roll no, student name, batch id, total fee for the course 'C#.NET'
SELECT CourseId FROM Course WHERE CourseTitle = 'C#.NET'
SELECT BatchId FROM Batch WHERE CourseId = 101
SELECT * FROM Student WHERE BatchId IN (201, 202)
-- Subquery
SELECT * FROM Student WHERE BatchId IN (SELECT BatchId FROM Batch WHERE CourseId = (
    SELECT CourseId FROM Course WHERE CourseTitle = 'C#.NET')
)
