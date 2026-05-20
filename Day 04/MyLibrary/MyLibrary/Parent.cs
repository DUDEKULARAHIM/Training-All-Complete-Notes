namespace MyLibrary;

public class Parent
{
    public void Greet() {
        System.Console.WriteLine("Welcome by parent");
    }
    public virtual void Wish() {    // Virtual method
        System.Console.WriteLine("Good afternoon by parent");
    }
}
