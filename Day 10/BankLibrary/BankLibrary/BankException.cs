using System;

namespace BankLibrary;

public class BankException : Exception
{
    public BankException(string errMsg) : base(errMsg)
    {
        
    }
}
