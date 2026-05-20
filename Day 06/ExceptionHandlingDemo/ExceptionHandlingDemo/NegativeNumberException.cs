using System;
using System.Net.Http.Headers;

namespace ExceptionHandlingDemo;

public class NegativeNumberException : Exception
{
    public NegativeNumberException(string errMsg) : base(errMsg)
    {
        //Message = errMsg;
    }
}
