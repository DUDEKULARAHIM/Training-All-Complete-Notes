using Microsoft.Data.SqlClient;

SqlConnection connection = new SqlConnection();
connection.ConnectionString = @"data source=LTIN719146\SQLEXPRESS; database=CTSDB; integrated security=true; trust server certificate=true";
SqlCommand command = new SqlCommand();
command.Connection = connection;

Console.Write("Enter emp id to update: ");
int empId = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter the new salary: ");
decimal salary = Convert.ToDecimal(Console.ReadLine());
command.CommandText = "UPDATE Employee SET Salary=@SAL WHERE EmpId=@EID";
command.Parameters.AddWithValue("@EID", empId);
command.Parameters.AddWithValue("@SAL", salary);

connection.Open();
command.ExecuteNonQuery();
connection.Close();
System.Console.WriteLine("Employee salary updated");
