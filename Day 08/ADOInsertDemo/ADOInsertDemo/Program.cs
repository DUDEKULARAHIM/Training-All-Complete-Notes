using Microsoft.Data.SqlClient;

SqlConnection connection = new SqlConnection();
connection.ConnectionString = @"data source=LTIN719146\SQLEXPRESS; database=CTSDB; integrated security=true; trust server certificate=true";
SqlCommand command = new SqlCommand();
command.Connection = connection;

Console.Write("Enter emp id: ");
int empId = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter name: ");
string empName = Console.ReadLine();
Console.Write("Enter salary: ");
decimal salary = Convert.ToDecimal(Console.ReadLine());

//command.CommandText = "INSERT INTO Employee VALUES(" + empId + ", '" + empName + "', " + salary + ")";
command.CommandText = "INSERT INTO Employee VALUES(@EID, @ENAME, @SAL)";
command.Parameters.AddWithValue("@EID", empId);
command.Parameters.AddWithValue("@ENAME", empName);
command.Parameters.AddWithValue("@SAL", salary);
connection.Open();
command.ExecuteNonQuery();  // Execute DDL and DML statements
connection.Close();
Console.WriteLine("New employee added");

