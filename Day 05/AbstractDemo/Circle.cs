using System;

namespace AbstractDemo;

public class Circle : Shape
{
    double radius;
    public override double Area
    {
        get { return Math.PI * radius * radius; }
    }
    public override void Draw()
    {
        System.Console.WriteLine("Drawing a circle");
    }
    public Circle(double rad)
    {
        radius = rad;
    }
}
