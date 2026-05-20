string[] names;     // Declare an array
names = new string[5];  // Instantiating the array
for(int i=0; i<5; i++)
{
    Console.Write("Enter a name: ");
    names[i] = Console.ReadLine();
}
System.Console.WriteLine("Names in the array are...");
for(int i=0; i<5; i++)
    System.Console.WriteLine(names[i]);
// OR
foreach(string name in names)
    System.Console.WriteLine(name);
Console.Write("Enter the name to search: ");
string sname = Console.ReadLine();
int pos = Array.IndexOf(names, sname);
if (pos >= 0)
    System.Console.WriteLine($"Name found in position {pos}");
else
    System.Console.WriteLine("Name not found in the array");
Array.Sort(names);
System.Console.WriteLine("Names in alphabetical order...");
foreach(string name in names)
    System.Console.WriteLine(name);
Array.Reverse(names);
System.Console.WriteLine("Names in reverse order...");
foreach(string name in names)
    System.Console.WriteLine(name);
