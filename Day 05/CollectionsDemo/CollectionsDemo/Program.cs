using System.Collections;

ArrayList fruits = new ArrayList();
fruits.Add("Apple");
fruits.Add("Banana");
fruits.Add("Grape");
fruits.Add("Mango");
fruits.Add("Orange");
fruits.Remove("Grape");
System.Console.WriteLine("List of fruits...");
foreach(string fruit in fruits)
    System.Console.WriteLine(fruit);

Stack books = new Stack();  // Last In First Out (LIFO)
books.Push("Programming in C");
books.Push("C++ Programming");
books.Push("Learn Java in 21 Days");
books.Push("C# Complete Reference");
System.Console.WriteLine("Books in the stack...");
while(books.Count != 0)
    System.Console.WriteLine(books.Pop());

Queue documents = new Queue();
documents.Enqueue("Doc1");
documents.Enqueue("Doc2");
documents.Enqueue("Doc3");
documents.Enqueue("Doc4");
System.Console.WriteLine("Documents in the printer queue...");
while(documents.Count != 0)
    System.Console.WriteLine(documents.Dequeue());

Hashtable currencies = new Hashtable();
currencies.Add('$', "USD");
currencies.Add('E', "EUR");
currencies.Add('R', "INR");
currencies.Add('Y', "YEN");
System.Console.WriteLine($"The currency for the symbol R is {currencies['R']}");
