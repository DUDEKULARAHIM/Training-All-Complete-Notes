using System;

namespace InterfaceDemo;

public class Circle : IShape, IShape2
{
    double radius;
    public double Area
    {
        get { return Math.PI * radius * radius; }
    }
    public void Draw()
    {
        System.Console.WriteLine("Drawing a circle");
    }
    public void Paint()
    {
        System.Console.WriteLine("Painting the circle");
    }
    public Circle(double rad)
    {
        radius = rad;
    }
}
