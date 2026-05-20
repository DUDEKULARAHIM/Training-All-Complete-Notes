class Employee {
    public int EmpId { get; set; }  // Automatic Property
    public string EmpName { get; set; } // prop
    public decimal Salary { get; set; }
    public void Method1() { }
}
static class Abc {
    public static void Method2(this Employee emp) { }   // Extension Method
    public static bool IsValidEmail(this string s) {
        if (s.Contains('@'))
            return true;
        else
            return false;
    }
}
class Program {
    public static void Main() {
        string email = "abc@xyz.com";
        if (email.IsValidEmail())
            System.Console.WriteLine("Valid email");
        else
            System.Console.WriteLine("Invalid email");
        var num = 5;    // Implicitly typed local variable
        System.Console.WriteLine(num);
        //num = "Apple";    // Error
        // Object Initializer
        Employee emp = new Employee() { EmpId=101, EmpName="Ramesh", Salary=35000 };
        Employee emp2 = new Employee() { EmpId=102, EmpName="Devi", Salary=36000 };
        Employee emp3 = new Employee() { EmpId=103, EmpName="Suresh", Salary=34500 };
        // Collection Initializer
        List<Employee> employees = new List<Employee>() { emp, emp2, emp3, new Employee { EmpId=104, EmpName="Sandhya", Salary=38000 }, new Employee { EmpId = 105, EmpName="Usha", Salary=37500 } };
        // Anonymous Type
        var customer = new { CustId=501, CustName="Wipro", CustAddr="Bengaluru" };
        System.Console.WriteLine($"Customer ID: {customer.CustId}, Name: {customer.CustName}, Address: {customer.CustAddr}");
        //customer.CustAddr = "Mysore"; // Properties in anonymous types are read-only
    }
}