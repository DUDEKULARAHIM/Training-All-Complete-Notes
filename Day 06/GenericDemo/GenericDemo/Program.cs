class Program
{
    /*static void Swap(ref int x, ref int y)
    {
        int t=x;    x=y;    y=t;
    }
    static void Swap(ref double x, ref double y)
    {
        double t=x; x=y;    y=t;
    }*/
    /*static void Swap(ref object x, ref object y)
    {
        object t=x; x=y;    y=t;
    }*/
    static void Swap<T>(ref T x, ref T y) { // Generic Method
        T t=x; x=y; y=t;
    }
    public static void Main() {
        int n1, n2;
        n1 = 4; n2 = 5;
        //object on1 = n1;    // Boxing
        //object on2 = n2;
        Swap<int>(ref n1, ref n2);
        //n1 = (int)on1;      // Unboxing
        //n2 = (int)on2;
        double a1, a2;
        a1 = 4.67;  a2 = 32.5;
        Swap(ref a1, ref a2);
    }
}
