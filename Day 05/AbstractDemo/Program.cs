using AbstractDemo;

Shape shape;
shape = new Rectangle(6.2, 3.5);
shape.Draw();
System.Console.WriteLine($"Area of the circle is {shape.Area}");
shape.Erase();
shape = new Circle(5.8);
shape.Draw();
System.Console.WriteLine($"Area of the circle is {shape.Area}");
shape.Erase();
