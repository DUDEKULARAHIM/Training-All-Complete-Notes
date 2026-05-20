using System;
using Microsoft.Data.SqlClient;
namespace EmployeeLibrary;
public class ADOEmployeeRepository : IEmployeeRepository {
    SqlConnection connection;
    SqlCommand command;
    public ADOEmployeeRepository() {
        connection = new SqlConnection();
        connection.ConnectionString = @"data source=LTIN719146\SQLEXPRESS; database=CTSDB; integrated security=true; trust server certificate=true";
        command = new SqlCommand();
        command.Connection = connection;
    }
    public void AddEmployee(Employee employee) {
        command.CommandText = "INSERT INTO Employee VALUES(@EID, @ENAME, @SAL)";
        command.Parameters.Clear();
        command.Parameters.AddWithValue("@EID", employee.EmpId);
        command.Parameters.AddWithValue("@ENAME", employee.EmpName);
        command.Parameters.AddWithValue("@SAL", employee.Salary);
        connection.Open();
        command.ExecuteNonQuery();
        connection.Close();
    }
    public void DeleteEmployee(int eid) {
        command.CommandText = "DELETE FROM Employee WHERE EmpId = " + eid;
        connection.Open();
        command.ExecuteNonQuery();
        connection.Close();
    }
    public List<Employee> GetAllEmployees() {
        command.CommandText = "SELECT * FROM EMPLOYEE";
        connection.Open();
        SqlDataReader reader = command.ExecuteReader();
        List<Employee> employees = new List<Employee>();
        while(reader.Read()) {
            Employee employee = new Employee();
            employee.EmpId = (int)reader["EmpId"];
            employee.EmpName = (string)reader["EmpName"];
            employee.Salary = (decimal)reader["Salary"];
            employees.Add(employee);
        }
        connection.Close();
        return employees;
    }
    public Employee GetEmployee(int eid) {
        command.CommandText = "SELECT * FROM Employee WHERE EmpId = " + eid;
        connection.Open();
        SqlDataReader reader = command.ExecuteReader();
        if (reader.HasRows) {
            reader.Read();
            Employee employee = new Employee();
            employee.EmpId = (int)reader["EmpId"];
            employee.EmpName = (string)reader["EmpName"];
            employee.Salary = (decimal)reader["Salary"];
            connection.Close();
            return employee;
        }
        else {
            connection.Close();
            throw new EmployeeException("No such emp id");
        }
    }
    public void UpdateEmployee(int eid, Employee employee) {
        command.CommandText = "UPDATE Employee SET EmpName=@ENAME, Salary=@SAL WHERE EmpId=@EID";
        command.Parameters.Clear();
        command.Parameters.AddWithValue("@EID", employee.EmpId);
        command.Parameters.AddWithValue("@ENAME", employee.EmpName);
        command.Parameters.AddWithValue("@SAL", employee.Salary);
        connection.Open();
        command.ExecuteNonQuery();
        connection.Close();
    }
}
