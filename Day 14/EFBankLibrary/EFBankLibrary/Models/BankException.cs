using System;

namespace EFBankLibrary.Models;

public class BankException : Exception
{
    public BankException(string errMsg) : base(errMsg)
    {
        
    }
}
