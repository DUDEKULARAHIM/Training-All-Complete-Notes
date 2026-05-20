class Sambar
{
    //private Sambar() {}
}
class Dal
{
    public Sambar CreateSambar()  // Factory Method
    {
        Sambar obj = new Sambar();
        return obj;
    }
}
class Program
{
    public static void Main()
    {
        Dal obj2 = new Dal();
        Sambar obj1 = obj2.CreateSambar();
        //Sambar sambar = new Sambar();
    }
}