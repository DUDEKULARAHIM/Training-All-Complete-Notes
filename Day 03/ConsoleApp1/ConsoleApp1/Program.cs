// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
int num1;
System.Int32 num2;
Console.Write("Enter a number: ");
//num1 = int.Parse(Console.ReadLine());
// OR
num1 = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter name: ");
string name = Console.ReadLine();
System.Console.WriteLine("Number = {0}", num1);
System.Console.WriteLine("Number = {0}, Name = {1}", num1, name);
// OR String Interpolation
System.Console.WriteLine($"Number = {num1}, Name = {name}");

