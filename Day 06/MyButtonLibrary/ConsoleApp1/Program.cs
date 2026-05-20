using MyButtonLibrary;

class Program {
    public static void Main() {
        MyButton btn1 = new MyButton();
        btn1.Click += new MyDelegate(btn1_Click);   // Attach an event handler
        btn1.SimulateClick("Hi");
        MyButton btn2 = new MyButton();
        btn2.Click += new MyDelegate(btn2_Click);
        btn2.SimulateClick("Hello");
        MyButton btn3 = new MyButton();
        btn3.Click += delegate(string s)    // Anonymous method
        {
            System.Console.WriteLine($"Btn3 was clicked with message {s}");
        };
        btn3.SimulateClick("Welcome");
    }
    // Event handlers
    private static void btn2_Click(string s) {
        System.Console.WriteLine($"Btn2 clicked with message {s}");
    }
    private static void btn1_Click(string s) {
        System.Console.WriteLine($"Btn1 clicked with message {s}");
    }
}