using System;
 
namespace ProductLibrary;
 
class Program
{
    static IProductRepository productRepository = new ADOProductRepository();
    public static void Main()
    {
        while(true)
        {
            Console.WriteLine("---------Menu---------");
            Console.WriteLine("1.Add Product");
            Console.WriteLine("2.View Product");
            Console.WriteLine("3.View All Products");
            Console.WriteLine("4.View All Products by Category");
            Console.WriteLine("5.Update Product");
            Console.WriteLine("6.Delete Product");
            Console.WriteLine("7.Quit");
            Console.Write("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine());
            switch(choice)
            {
                case 1: AddProduct(); break;
                case 2: GetProduct(); break;
                case 3: GetAllProducts(); break;
                case 4: GetProductByCategory(); break;
                case 5: UpdateProduct(); break;
                case 6: DeleteProduct(); break;
                case 7: return;
                default: Console.WriteLine("Invalid Choice.\nQuitting the application...");
                return;
            }
        }
    }
    private static void AddProduct()
    {
        Product product = new Product();
        Console.Write("Enter Product Id(Exactly 3 digits): ");
        product.ProductId = int.Parse(Console.ReadLine());
        Console.Write("Enter Product Name : ");
        product.ProductName = Console.ReadLine();
        Console.Write("Enter Product Category : ");
        product.Category = Console.ReadLine();
        Console.Write("Enter Product Price : ");
        product.Price = decimal.Parse(Console.ReadLine());
        productRepository.AddProduct(product);
        System.Console.WriteLine("New product added");
    }
    private static void GetProduct()
    {
        Console.Write("Enter Product id : ");
        int pid = int.Parse(Console.ReadLine());
        try {
        Product product = productRepository.GetProduct(pid);
        Console.WriteLine("Product Details :-");
        Console.WriteLine($"Id : {product.ProductId}");
        Console.WriteLine($"Name : {product.ProductName}");
        Console.WriteLine($"Category : {product.Category}");
        Console.WriteLine($"Price : {product.Price}");
        }
        catch(ProductException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
    private static void GetAllProducts()
    {
        Console.WriteLine("Listing all the Products...");
        List<Product> allProducts = productRepository.GetAllProducts();
        foreach(Product product in allProducts)
        {
            Console.WriteLine($"Id = {product.ProductId}, Name = {product.ProductName}, Category={product.Category}, Price={product.Price}");
        }
    }
    private static void GetProductByCategory()
    {
        Console.Write("Enter Category to Search : ");
        string category = Console.ReadLine();
        try {
            List<Product> products = productRepository.GetProductsByCategory(category);
            Console.WriteLine($"Listing Products of Category {category}...");
            foreach(Product product in products)
            {
                Console.WriteLine($"Id = {product.ProductId}, Name = {product.ProductName}, Category={product.Category}, Price={product.Price}");
            }
        }
        catch(ProductException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
    private static void UpdateProduct()
    {
        Console.Write("Enter product id to update: ");
        int pid = int.Parse(Console.ReadLine());
        try
        {
            Product product = productRepository.GetProduct(pid);
            Console.Write("Enter new Product Name : ");
            product.ProductName = Console.ReadLine();
            Console.Write("Enter new Product Category : ");
            product.Category = Console.ReadLine();
            Console.Write("Enter new Product Price : ");
            product.Price = decimal.Parse(Console.ReadLine());
            productRepository.UpdateProduct(pid,product);
            System.Console.WriteLine("Product details updated");
        }
        catch(ProductException ex)
        {
            System.Console.WriteLine(ex.Message);
        }   
    }
 
    private static void DeleteProduct()
    {
        Console.Write("Enter Product Id to delete: ");
        int pid = int.Parse(Console.ReadLine());
        try
        {
            Product product = productRepository.GetProduct(pid);
            Console.WriteLine($"Id = {product.ProductId}, Name = {product.ProductName}, Category={product.Category}, Price={product.Price}");
            Console.Write("Are you sure to delete? ");
            char ch = Convert.ToChar(Console.ReadLine());
            if (ch == 'y') {            
                productRepository.DeleteProduct(pid);
                System.Console.WriteLine("Product deleted");
            }
        }
        catch(ProductException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}
