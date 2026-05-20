using System;

namespace StaticDemo;

public class Employee {
    private int empId;  // Instance field
    public int EmpId {
        get { return empId; }
        set { empId = value; }
    }
    static int empCount; // Static field
    public static int EmpCount { // Static Property
        get { return empCount; }
        set { empCount = value; }
    }
    static string message = "Hello";
    public static string GetMessage() {     // Static Method
        return message;
    }
    public Employee() {
        empCount++;
    }
    static Employee() {     // Static Constructor
        empCount = 100;
    }
}
