namespace AbstractDemo;

public class Rectangle : Shape
{
    double length, breadth;
    public override double Area
    {
        get { return length * breadth; }
    }
    public override void Draw()
    {
        System.Console.WriteLine("Drawing a rectangle");
    }
    public Rectangle(double len, double bre)
    {
        length = len;
        breadth = bre;
    }
}
