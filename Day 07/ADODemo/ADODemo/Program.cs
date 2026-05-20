using Microsoft.Data.SqlClient;
internal class Program {
    private static void Main(string[] args) {
        SqlConnection connection = new SqlConnection();
        connection.ConnectionString = @"data source=LTIN717993\SQLEXPRESS; database=CTSDB; integrated security=true; trust server certificate=true";
        try {
            connection.Open();
            System.Console.WriteLine("Successfully connected to CTSDB");
        }
        catch(Exception ex) {
            System.Console.WriteLine(ex.Message);
        }
        finally {
            connection.Close();
        }
    }
}