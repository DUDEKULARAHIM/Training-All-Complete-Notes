using System;

namespace EmployeeLibrary;

public class EmployeeException : Exception
{
    public EmployeeException(string errMsg) : base(errMsg)
    {
        
    }
}
