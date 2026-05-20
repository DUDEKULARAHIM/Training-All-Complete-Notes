using System;

namespace ProductLibrary;

public class ProductException : Exception
{
    public ProductException(string errMsg) : base(errMsg)
    {
        
    }
}
