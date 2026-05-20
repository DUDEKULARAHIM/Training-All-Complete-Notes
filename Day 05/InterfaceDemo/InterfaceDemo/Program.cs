using InterfaceDemo;

//IShape shape;
Rectangle shape;
shape = new Rectangle(6.2, 3.5);
shape.Draw();
System.Console.WriteLine($"Area of the circle is {shape.Area}");
shape.Paint();
Circle shape2 = new Circle(5.8);
shape2.Draw();
System.Console.WriteLine($"Area of the circle is {shape2.Area}");
shape2.Paint();
