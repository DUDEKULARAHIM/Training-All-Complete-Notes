using System;
using Microsoft.Data.SqlClient;
namespace ProductLibrary;

public class ADOProductRepository : IProductRepository
{
    SqlConnection connection;
    SqlCommand command;
    public ADOProductRepository()
    {
        connection = new SqlConnection();
        connection.ConnectionString = @"data source=LTIN719146\SQLEXPRESS; database=CTSDB; integrated security=true; trust server certificate=true";
        command = new SqlCommand();
        command.Connection = connection;
    }
    public void AddProduct(Product product)
    {
        command.CommandText = "INSERT INTO Product VALUES(@PID, @PNAME, @CAT, @PRICE)";
        command.Parameters.Clear();
        command.Parameters.AddWithValue("@PID", product.ProductId);
        command.Parameters.AddWithValue("@PNAME", product.ProductName);
        command.Parameters.AddWithValue("@CAT", product.Category);
        command.Parameters.AddWithValue("@PRICE", product.Price);
        connection.Open();
        command.ExecuteNonQuery();
        connection.Close();
    }
    public void DeleteProduct(int pid)
    {
        command.CommandText = "DELETE FROM Product WHERE ProductId = " + pid;
        connection.Open();
        command.ExecuteNonQuery();
        connection.Close();
    }
    public List<Product> GetAllProducts()
    {
        command.CommandText = "SELECT * FROM Product";
        List<Product> products = new List<Product>();
        connection.Open();
        SqlDataReader reader = command.ExecuteReader();
        while(reader.Read())
        {
            Product product = new Product();
            product.ProductId = (int)reader["ProductId"];
            product.ProductName = (string)reader["ProductName"];
            product.Category = (string)reader["Category"];
            product.Price = (decimal)reader["Price"];
            products.Add(product);
        }
        connection.Close();
        return products;
    }
    public Product GetProduct(int pid)
    {
        command.CommandText = "SELECT * FROM Product WHERE ProductId = " + pid;
        connection.Open();
        SqlDataReader reader = command.ExecuteReader();
        if (reader.HasRows)
        {
            reader.Read();
            Product product = new Product();
            product.ProductId = (int)reader["ProductId"];
            product.ProductName = (string)reader["ProductName"];
            product.Category = (string)reader["Category"];
            product.Price = (decimal)reader["Price"];
            connection.Close();
            return product;
        }
        else
        {
            connection.Close();
            throw new ProductException("No such product id");
        }
    }
    public List<Product> GetProductsByCategory(string category) {
        command.CommandText = $"SELECT * FROM Product WHERE Category='{category}'";
        List<Product> products = new List<Product>();
        connection.Open();
        SqlDataReader reader = command.ExecuteReader();
        if (reader.HasRows) {
            while(reader.Read()) {
                Product product = new Product();
                product.ProductId = (int)reader["ProductId"];
                product.ProductName = (string)reader["ProductName"];
                product.Category = (string)reader["Category"];
                product.Price = (decimal)reader["Price"];
                products.Add(product);
            }
            connection.Close();
            return products;
        }
        else {
            connection.Close();
            throw new ProductException("No products in this category");
        }
    }
    public void UpdateProduct(int pid, Product product)
    {
        command.CommandText = "UPDATE Product SET ProductName=@PNAME, Category=@CAT, Price=@PRICE WHERE ProductId=@PID";
        command.Parameters.Clear();
        command.Parameters.AddWithValue("@PID", product.ProductId);
        command.Parameters.AddWithValue("@PNAME", product.ProductName);
        command.Parameters.AddWithValue("@CAT", product.Category);
        command.Parameters.AddWithValue("@PRICE", product.Price);
        connection.Open();
        command.ExecuteNonQuery();
        connection.Close();
    }
}
