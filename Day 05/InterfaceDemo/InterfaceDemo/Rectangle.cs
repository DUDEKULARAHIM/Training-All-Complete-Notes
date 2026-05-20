namespace InterfaceDemo;

public class Rectangle : IShape, IShape2
{
    double length, breadth;
    public double Area
    {
        get { return length * breadth; }
    }
    public void Draw()
    {
        System.Console.WriteLine("Drawing a rectangle");
    }
    public void Paint()
    {
        System.Console.WriteLine("Painting the rectangle");
    }
    public Rectangle(double len, double bre)
    {
        length = len;
        breadth = bre;
    }
}
