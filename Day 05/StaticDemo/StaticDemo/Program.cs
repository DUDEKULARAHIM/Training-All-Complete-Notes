using StaticDemo;

System.Console.WriteLine(Employee.GetMessage());
Console.WriteLine($"No. of emps = {Employee.EmpCount}");
Employee emp1, emp2;
emp1 = new Employee();
Console.WriteLine($"No. of emps = {Employee.EmpCount}");
emp2 = new Employee();
Console.WriteLine($"No. of emps = {Employee.EmpCount}");
