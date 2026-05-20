class Program {
    static void Increment(int x) {    // In parameter (pass by value)
        x++;
    }
    static void AddnMultiply(int x, int y, out int sum, out int product) { // Out param
        sum = x + y;
        product = x * y;
    }
    static void Swap(ref int x, ref int y) {
        int t = x; x = y; y = t;
    }
    static void PrintNames(params string[] names) { // Parameter array
        foreach(string name in names)
            System.Console.WriteLine(name);
    }
    /*static void SendEmail(string fromAddr, string toAddr) {
        // some code to send email
    }
    static void SendEmail(string fromAddr, string toAddr, string ccAddr) {
        // some code to send email
    }
    static void SendEmail(string fromAddr, string toAddr, string ccAddr, string bccAddr) {
        // some code to send email
    }*/
    static void SendEmail(string fromAddr, string toAddr, string ccAddr="", string bccAddr=null) {  // Optional Parameters
        // some code to send email
    }
    public static void Main() {
        SendEmail("abc@cognizant.com", "xyz@cognizant.com");
        SendEmail("abc@cognizant.com", "xyz@cognizant.com", "bcd@cognizant.com");
        SendEmail("abc@cognizant.com", "xyz@cognizant.com", "bcd@cognizant.com", "cde@cognizant.com");
        SendEmail("abc@cognizant.com", "xyz@cognizant.com", bccAddr: "cde@cognizant.com");
        int num = 5;
        Increment(num);
        System.Console.WriteLine($"Number = {num}");    //  5
        int num1, num2, result1, result2;
        num1 = 4; num2 = 5;
        AddnMultiply(num1, num2, out result1, out result2);
        System.Console.WriteLine($"Sum = {result1}, Product = {result2}");
        Swap(ref num1, ref num2);
        System.Console.WriteLine($"Num1 = {num1}, Num2 = {num2}");
        PrintNames("Apple", "Banana", "Grape", "Orange");
        PrintNames("Ramesh", "Devi", "Suresh");
        Swap(y: ref num2, x: ref num1);     // Named arguments
        /*string[] fruits = { "Apple", "Banana", "Grape", "Orange" };
        PrintNames(fruits);
        string[] empnames = { "Ramesh", "Devi", "Suresh" };
        PrintNames(empnames);*/
    }
}