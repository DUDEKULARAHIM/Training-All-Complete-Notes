static class MyClass {
    static int num;
    public static void Method1() { }
}
//class MyClass2 : MyClass {}
partial class Sample {
    public void Method1() {}
    public void Method2() {}
    public void Method3() {}
}
partial class Sample {
    public void Method4() {}
    public void Method5() {}
    public void Method6() {}
    private string name;
    public string Name {    // Property with multiple access modifiers
        get { return name; }
        protected set { name = value; }
    }   
}
class Program {
    public static void Main() {
        Sample obj = null;
        int? x = null;  // Nullable type
        System.Console.WriteLine(obj.Name);
        //obj.Name = "Ramesh";
    }
}