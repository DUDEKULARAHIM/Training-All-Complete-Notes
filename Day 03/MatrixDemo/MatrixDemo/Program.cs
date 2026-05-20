int[,] matrix = new int[4, 3];  // 2D Array (Matrix)
int[,,] cube = new int[3,2,4];  // 3D Array (Cube)
for(int r=0; r<4; r++)
{
    for(int c=0; c<3; c++)
    {
        Console.Write("Enter a number: ");
        matrix[r,c] = Convert.ToInt32(Console.ReadLine());
    }
}
System.Console.WriteLine("Elements in the matrix are...");
for(int r=0; r<4; r++)
{
    for(int c=0; c<3; c++)
    {
        Console.Write(matrix[r,c]);
        Console.Write("\t");
    }
    System.Console.WriteLine(); 
}