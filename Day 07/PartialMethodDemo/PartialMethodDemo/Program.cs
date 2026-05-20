partial class ReportPrinter {
    partial void PrintHeader();
    partial void PrintFooter();
    public void PrintReport()
    {
        PrintHeader();
        PrintBody();
        PrintFooter();
    }
    private void PrintBody() { System.Console.WriteLine("This is the body"); }
}
partial class ReportPrinter {
    //partial void PrintHeader() { System.Console.WriteLine("This is the header"); }
    partial void PrintFooter() { System.Console.WriteLine("This is the footer"); }
}
class Program {
    public static void Main()
    {
        ReportPrinter rpt = new ReportPrinter();
        rpt.PrintReport();
    }
}