using System;

namespace EFInstituteLibrary.Models;

public class InstituteException : Exception
{
    public InstituteException(string errMsg) : base(errMsg)
    {
        
    }
}
