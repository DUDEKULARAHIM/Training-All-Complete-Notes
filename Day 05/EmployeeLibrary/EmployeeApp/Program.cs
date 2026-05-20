using EmployeeLibrary;
class Program {
    static IEmployeeRepository empRepo = new EmployeeRepository();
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
            switch(choice) 
                case 1: AddEmp(); break;
                case 2: ViewEmp(); break;
                case 3: ViewAllEmps(); break;
                case 4: UpdateEmp(); break;
                case 5: DeleteEmp(); break;
                case 6: return;
            
        }
    }
}