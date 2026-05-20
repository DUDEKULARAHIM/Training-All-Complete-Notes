using Microsoft.Data.SqlClient;

SqlConnection connection = new SqlConnection();
connection.ConnectionString = @"data source=LTIN719146\SQLEXPRESS; database=CTSDB; integrated security=true; trust server certificate=true";
SqlCommand command = new SqlCommand();
command.Connection = connection;

Console.Write("Enter emp id to view: ");
int empId = Convert.ToInt32(Console.ReadLine());
command.CommandText = "SELECT * FROM Employee WHERE EmpId = " + empId;
connection.Open();
SqlDataReader reader = command.ExecuteReader(); // SELECT returning multiple rows/columns
if (reader.HasRows) {
    reader.Read();
    string empName = (string)reader["EmpName"];
    decimal salary = (decimal)reader["Salary"];
    System.Console.WriteLine($"Name: {empName}, Salary: {salary}");
}
else {
    System.Console.WriteLine("No such emp id");
}
connection.Close();
