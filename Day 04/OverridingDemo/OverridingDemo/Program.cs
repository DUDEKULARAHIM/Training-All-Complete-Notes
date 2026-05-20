class Parent {
    public void Greet() {
        System.Console.WriteLine("Welcome by parent");
    }
    public virtual void Wish() {    // Virtual method
        System.Console.WriteLine("Good afternoon by parent");
    }
}
class Child : Parent {
    public int Greet() {   // Shadowing/Hiding
        System.Console.WriteLine("Welcome by child");
        return 1;
    }
    public override void Wish() {   // Overriding
        System.Console.WriteLine("Good afternoon by child");
    }
}
class Program {
    public static void Main() {
        Parent obj;
        obj = new Child();
        obj.Greet();    // Compile-time polymorphism (early binding)
        obj.Wish();     // Run-time polymorphism (late binding)
    }
}