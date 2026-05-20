using Microsoft.Data.SqlClient;

SqlConnection connection = new SqlConnection();
connection.ConnectionString = @"data source=LTIN719146\SQLEXPRESS; database=CTSDB; integrated security=true; trust server certificate=true";
SqlCommand command = new SqlCommand();
command.Connection = connection;

command.CommandText = "SELECT * FROM EMPLOYEE";
connection.Open();
SqlDataReader reader = command.ExecuteReader();
System.Console.WriteLine("List of all employees...");
while(reader.Read()) {
    int empId = (int)reader["EmpId"];
    string empName = (string)reader["EmpName"];
    decimal salary = (decimal)reader["Salary"];
    System.Console.WriteLine($"Emp ID: {empId}, Name: {empName}, Salary: {salary}");
}
connection.Close();
