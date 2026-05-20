using System;

namespace EFPurchaseOrderLibrary.Models;

public class POException : Exception
{
    public POException(string errMsg) : base(errMsg)
    {
        
    }
}
