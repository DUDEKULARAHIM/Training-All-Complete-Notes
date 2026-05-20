class Sample {
    static Sample obj;
    static int count;
    private Sample() {  }
    public static Sample CreateObject() {
        //if (obj == null)
        if (count == 0) {
            obj = new Sample();
            count++;
        }
        return obj;
    }
}
class Program {
    public static void Main() {
        Sample obj1 = Sample.CreateObject();
        Sample obj2 = Sample.CreateObject();
        if (obj1 == obj2)
            System.Console.WriteLine("Both are same");
        else
            System.Console.WriteLine("Objects are different");
    }
}