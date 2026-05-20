using System;
using System.Collections;

namespace EmployeeLibrary;

public class EmployeeRepository : IEmployeeRepository {
    List<Employee> employees = new List<Employee>();
    public void AddEmployee(Employee employee) {
        employees.Add(employee);
    }
    public void DeleteEmployee(int eid) {
        Employee emp2del = GetEmployee(eid);
        employees.Remove(emp2del);
    }
    public List<Employee> GetAllEmployees() {
        return employees;   
    }
    public Employee GetEmployee(int eid) {
        /*Employee employee = null;
        foreach(Employee emp in employees) {
            if (emp.EmpId == eid) {
                employee = emp;
                break;
            }
        }
        if (employee == null)
            throw new EmployeeException("No such emp id");
        else
            return employee;*/
        try {
            //Employee employee = employees.Single(e => e.EmpId == eid);
            Employee employee = (from e in employees where e.EmpId == eid select e).First();
            return employee;
        }
        catch {
            throw new EmployeeException("No such emp id");
        }
    }
    public void UpdateEmployee(int eid, Employee employee) {
        Employee emp2edit = GetEmployee(eid);
        emp2edit.EmpName = employee.EmpName;
        emp2edit.Salary = employee.Salary;
    }
}
