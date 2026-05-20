using ExceptionHandlingDemo;
try {
    Console.Write("Enter first numnber: ");
    int num1 = Convert.ToInt32(Console.ReadLine());
    if (num1 < 0)
        throw new NegativeNumberException("First number cannot be negative");
    Console.Write("Enter second number: ");
    int num2 = Convert.ToInt32(Console.ReadLine());   
    if (num2 == 0)
        throw new DivideByZeroException("Second number cannot be zero");
    if (num2 < 0)
        throw new NegativeNumberException("Second number cannot be negative");
    int result = num1 / num2;
    System.Console.WriteLine($"Result = {result}");
}
catch(NegativeNumberException ex) {
    System.Console.WriteLine(ex.Message);
    return;
}
catch (DivideByZeroException ex) {
    System.Console.WriteLine(ex.Message);
    //System.Console.WriteLine("Second number cannot be zero");
}
catch (FormatException) {
    System.Console.WriteLine("Please enter only numbers");
}
catch (Exception ex) {
    System.Console.WriteLine(ex.Message);
}
finally {
    System.Console.WriteLine("This is always executed");
}
System.Console.WriteLine("Program continues...");
