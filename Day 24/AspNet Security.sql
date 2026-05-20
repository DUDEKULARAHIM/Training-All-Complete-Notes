use SecuredMvcAppDB

select * from aspnetusers

select * from AspNetRoles

insert into AspNetRoles(Id, Name) values(1, 'Admin')
insert into AspNetRoles(Id, Name) values(2, 'Dev')

select * from AspNetUserRoles

insert into AspNetUserRoles VALUES('ae18e34d-db30-4059-bc04-9cec323e8878', 1)
insert into AspNetUserRoles VALUES('55f882d0-d451-4985-8feb-ca6fa00dd4c3', 2)
