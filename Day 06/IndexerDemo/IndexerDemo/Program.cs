using System.Runtime.CompilerServices;

class Student {
    private string name;
    public string Name {
        get { return name; }
        set { name = value; }
    }
    int[] marks = new int[5];
    public int this[int i] {    // Indexer
        get { return marks[i]; }
        set { marks[i] = value; }
    }
    int[,] matrix = new int[4,3];
    public int this[int r, int c] {     // Indexer Overloading
        get { return matrix[r,c]; }
        set { matrix[r,c]=value; }
    }
    public string[] skills = new string[5];  
}
class Program {
    public static void Main() {
        Student stud = new Student();
        Console.Write("Enter name: ");
        stud.Name = Console.ReadLine();
        for(int i=0; i<5; i++) {
            Console.Write("Enter a mark: ");
            stud[i] = Convert.ToInt32(Console.ReadLine());
        }
    }
}