using System;
using System.Collections;

namespace EmployeeLibrary;

public class EmployeeRepository : IEmployeeRepository {
    ArrayList employees = new ArrayList();
    public void AddEmployee(Employee employee) {
        employees.Add(employee);
    }
    public void DeleteEmployee(int eid) {
        Employee emp2del = GetEmployee(eid);
        if (emp2del != null)
            employees.Remove(emp2del);
    }
    public ArrayList GetAllEmployees() {
        return employees;   
    }
    public Employee GetEmployee(int eid) {
        Employee employee = null;
        foreach(Employee emp in employees) {
            if (emp.EmpId == eid) {
                employee = emp;
                break;
            }
        }
        return employee;
    }
    public void UpdateEmployee(int eid, Employee employee) {
        Employee emp2edit = GetEmployee(eid);
        if (emp2edit != null) {
            emp2edit.EmpName = employee.EmpName;
            emp2edit.Salary = employee.Salary;
        }
    }
}
