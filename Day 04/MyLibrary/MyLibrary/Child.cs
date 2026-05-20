using System;

namespace MyLibrary;

public class Child : Parent {
    public int Greet() {   // Shadowing/Hiding
        System.Console.WriteLine("Welcome by child");
        return 1;
    }
    public override void Wish() {   // Overriding
        System.Console.WriteLine("Good afternoon by child");
    }
}
