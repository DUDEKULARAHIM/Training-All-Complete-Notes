using System;

namespace ProductLibrary;

public interface IProductRepository
{
    void AddProduct(Product product);
    void UpdateProduct(int pid, Product product);
    void DeleteProduct(int pid);
    Product GetProduct(int pid);
    List<Product> GetAllProducts();
    List<Product> GetProductsByCategory(string category);
}
