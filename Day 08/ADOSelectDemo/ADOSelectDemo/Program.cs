using Microsoft.Data.SqlClient;

SqlConnection connection = new SqlConnection();
connection.ConnectionString = @"data source=LTIN719146\SQLEXPRESS; database=CTSDB; integrated security=true; trust server certificate=true";
SqlCommand command = new SqlCommand();
command.Connection = connection;

Console.Write("Enter emp id to view: ");
int empId = Convert.ToInt32(Console.ReadLine());
command.CommandText = "SELECT EmpName FROM Employee WHERE EmpId = " + empId;
connection.Open();
string empName = (string)command.ExecuteScalar();   // SELECT returning a single value
connection.Close();

if (string.IsNullOrEmpty(empName))
    System.Console.WriteLine("No such emp id");
else
    System.Console.WriteLine($"Name: {empName}");
