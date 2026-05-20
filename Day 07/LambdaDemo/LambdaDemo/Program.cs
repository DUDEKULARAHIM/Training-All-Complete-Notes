class Employee {
    public int EmpId { get; set; }  // Automatic Property
    public string EmpName { get; set; } // prop
    public decimal Salary { get; set; }
}
class Program {
    public static void Main() {
        Employee emp = new Employee() { EmpId=101, EmpName="Ramesh", Salary=35000 };
        Employee emp2 = new Employee() { EmpId=102, EmpName="Devi", Salary=36000 };
        Employee emp3 = new Employee() { EmpId=103, EmpName="Suresh", Salary=34500 };
        List<Employee> employees = new List<Employee>() { emp, emp2, emp3, new Employee { EmpId=104, EmpName="Sandhya", Salary=38000 }, new Employee { EmpId = 105, EmpName="Usha", Salary=37500 } };
        // Display the details of the employees getting above 35000
        /*List<Employee> emps = new List<Employee>();
        foreach(Employee e in employees) {
            if (e.Salary > 35000)
                emps.Add(e);
        }*/
        // Lambda
        //var emps = employees.Where(e => e.Salary > 35000);
        // LINQ (Language Integrated Query)
        var emps = from e in employees where e.Salary > 35000 select e;
        System.Console.WriteLine("Emps getting above 35000...");
        foreach(Employee e in emps)
            System.Console.WriteLine($"Emp ID: {e.EmpId}, Name: {e.EmpName}, Salary: {e.Salary}");
        // Display the names of the emps getting above 35000
        //var empnames = employees.Where(e => e.Salary > 35000).Select(e => e.EmpName);
        var empnames = from e in employees where e.Salary > 35000 select e.EmpName;
        System.Console.WriteLine("Names of emps getting above 35000...");
        foreach(string ename in empnames)
            System.Console.WriteLine(ename);
        // Display the ids and names of the emps getting above 35000
        //var eidsnames = employees.Where(e => e.Salary > 35000).Select(e => new { e.EmpId, e.EmpName });
        var eidsnames = from e in employees where e.Salary > 35000 select new { e.EmpId, e.EmpName };
        System.Console.WriteLine("IDs and names of emps getting above 35000...");
        foreach(var x in eidsnames)
            System.Console.WriteLine($"Emp ID: {x.EmpId}, Name: {x.EmpName}");
        Console.Write("Enter emp id to view: ");
        int eid = Convert.ToInt32(Console.ReadLine());
        try {
            //Employee employee = employees.Single(e => e.EmpId == eid);
            Employee employee = (from e in employees where e.EmpId == eid select e).First();
            System.Console.WriteLine($"Emp ID: {employee.EmpId}, Name: {employee.EmpName}, Salary: {employee.Salary}");
        }
        catch {
            System.Console.WriteLine("No such emp id");
        }
        var emps2 = employees.Take(3);  // First 3 employees
        var emps3 = employees.Skip(2);  // 3rd to last employee
        var emps4 = employees.Skip(2).Take(2);  // 3rd and 4th employees
        var emps5 = employees.OrderBy(e => e.EmpName);  // Ascending order of empname
        var emps6 = employees.OrderByDescending(e => e.Salary); // Descending order of salary
    }
}

