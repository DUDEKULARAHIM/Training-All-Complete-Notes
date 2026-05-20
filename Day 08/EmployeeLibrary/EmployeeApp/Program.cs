using System.Collections;
using EmployeeLibrary;
class Program {
    //static IEmployeeRepository empRepo = new EmployeeRepository();
    static IEmployeeRepository empRepo = new ADOEmployeeRepository();
    public static void Main() {
        while(true) {
            System.Console.WriteLine("----------------");
            System.Console.WriteLine("- - - MENU - - -");
            System.Console.WriteLine("----------------");
            System.Console.WriteLine("1. Add Employee");
            System.Console.WriteLine("2. View Employee");
            System.Console.WriteLine("3. View All Emps");
            System.Console.WriteLine("4. Update Employee");;
            System.Console.WriteLine("5. Delete Employee");
            System.Console.WriteLine("6. Quit");
            Console.Write("Enter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());
            switch(choice) {
                case 1: AddEmp(); break;
                case 2: ViewEmp(); break;
                case 3: ViewAllEmps(); break;
                case 4: UpdateEmp(); break;
                case 5: DeleteEmp(); break;
                case 6: return;
            }
        }
    }
    private static void DeleteEmp() {
        Console.Write("Enter emp id to delete: ");
        int eid = Convert.ToInt32(Console.ReadLine());
        try {
            Employee emp = empRepo.GetEmployee(eid);
            System.Console.WriteLine($"Name: {emp.EmpName}, Salary: {emp.Salary}");
            Console.Write("Are you sure to delete? ");
            char ch = Convert.ToChar(Console.ReadLine());
            if (ch == 'y') {
                empRepo.DeleteEmployee(eid);
                System.Console.WriteLine("Employee deleted.");
            }
        }
        catch(EmployeeException ex) {
            System.Console.WriteLine(ex.Message);
        }
    }
    private static void UpdateEmp() {
        Console.Write("Enter emp id to update: ");
        int eid = Convert.ToInt32(Console.ReadLine());
        try {
            Employee emp = empRepo.GetEmployee(eid);
            System.Console.WriteLine($"Name: {emp.EmpName}, Salary: {emp.Salary}");
            Console.Write("Enter new name: ");
            emp.EmpName = Console.ReadLine();
            Console.Write("Enter new salary: ");
            emp.Salary = Convert.ToDecimal(Console.ReadLine());
            empRepo.UpdateEmployee(eid, emp);
            System.Console.WriteLine("Employee details updated");
        }
        catch(EmployeeException ex) {
            System.Console.WriteLine(ex.Message);
        }
    }
    private static void ViewAllEmps() {
        List<Employee> emps = empRepo.GetAllEmployees();
        System.Console.WriteLine("List of employees...");
        foreach(Employee emp in emps)
            Console.WriteLine($"Emp ID: {emp.EmpId}, Name: {emp.EmpName}, Salary: {emp.Salary}");
    }
    private static void ViewEmp() {
        Console.Write("Enter emp id to view: ");
        int eid = Convert.ToInt32(Console.ReadLine());
        try {
            Employee emp = empRepo.GetEmployee(eid);
            System.Console.WriteLine($"Name: {emp.EmpName}, Salary: {emp.Salary}");
        }
        catch(EmployeeException ex) {
            System.Console.WriteLine(ex.Message);
        }   
    }
    private static void AddEmp() {
        Employee emp = new Employee();
        Console.Write("Enter emp id: ");
        emp.EmpId = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter name: ");
        emp.EmpName = Console.ReadLine();
        Console.Write("Enter salary: ");
        emp.Salary = Convert.ToDecimal(Console.ReadLine());
        empRepo.AddEmployee(emp);
        System.Console.WriteLine("New employee added.");
    }
}