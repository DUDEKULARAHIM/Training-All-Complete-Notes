using System;
using EFPurchaseOrderLibrary.Models;

namespace EFPurchaseOrderLibrary.Repos;

public interface ISupplierRepository
{
    Task AddSupplierAsync(Supplier supplier);
    Task UpdateSupplierAsync(string sno, Supplier supplier);
    Task DeleteSupplierAsync(string sno);
    Task<List<Supplier>> GetAllSuppliersAsync();
    Task<Supplier> GetSupplierAsync(string sno);
}
