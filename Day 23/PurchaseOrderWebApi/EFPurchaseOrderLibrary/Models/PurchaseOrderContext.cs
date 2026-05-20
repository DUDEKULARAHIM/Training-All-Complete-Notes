using Microsoft.EntityFrameworkCore;
namespace EFPurchaseOrderLibrary.Models;
public class PurchaseOrderContext : DbContext
{
    public PurchaseOrderContext()
    { 
    }
    public PurchaseOrderContext(DbContextOptions<PurchaseOrderContext> options) : base(options)
    {
    }
    public virtual DbSet<Supplier> Suppliers { get; set; }
    public virtual DbSet<Item> Items { get; set; }
    public virtual DbSet<POMaster> POMasters { get; set; }
    public virtual DbSet<PODetail> PODetails { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("data source=LTIN719146\\SQLEXPRESS; database=PurchaseOrderDB; integrated security=true; trust server certificate=true");
    }
}
