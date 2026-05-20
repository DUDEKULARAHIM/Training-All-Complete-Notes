//#define DISPLAY

using System.Diagnostics;
class MyAttribute : Attribute { }
class Program {
    [Conditional("DISPLAY")]
    static void PrintVariable(object x)
    {
        System.Console.WriteLine(x);
    }
    [My]
    public static void Main()
    {
        int num = 5;
        PrintVariable(num);
        string name = "Cognizant";
        PrintVariable(name);
        DateTime today = DateTime.Now;
        PrintVariable(today);
    }
}