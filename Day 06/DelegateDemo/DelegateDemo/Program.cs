class Arithmetic {
    public int Add(int x, int y) {
        return x+y;
    }
    public int Subtract(int x, int y) {
        return x-y;
    }
    public int Multiply(int x, int y) {
        return x*y;
    }
}
delegate int MyDelegate(int x, int y);  // Declare a delegate
class Program {
    public static void Main() {
        Arithmetic arith = new Arithmetic();
        MyDelegate deleObj;     // Declare an object for the delegate
        deleObj = new MyDelegate(arith.Multiply);   // Point to a method
        System.Console.WriteLine(deleObj(4,5)); // Invoke the method indirectly
        deleObj = new MyDelegate(arith.Add);    // Point to another method
        System.Console.WriteLine(deleObj(4,5));
    }
}