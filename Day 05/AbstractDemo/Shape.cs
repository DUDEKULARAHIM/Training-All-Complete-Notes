using System;

namespace AbstractDemo;

public abstract class Shape
{
    public abstract double Area { get; }    // Abstract Property
    public abstract void Draw();    // Abstract Method
    public void Erase()
    {
        System.Console.WriteLine("Erasing the shape");
    }
}
