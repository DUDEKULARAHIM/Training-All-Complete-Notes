using System;
using Microsoft.EntityFrameworkCore;

namespace EFInstituteLibrary.Models;

public class InstituteDBContext : DbContext
{
    public InstituteDBContext()
    {     
    }
    public InstituteDBContext(DbContextOptions<InstituteDBContext> options) : base(options)
    {      
    }
    public virtual DbSet<Course> Courses { get; set; }
    public virtual DbSet<Batch> Batches { get; set; }
    public virtual DbSet<Student> Students { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"data source=LTIN719146\SQLEXPRESS; database=InstituteDB; integrated security=true; trust server certificate=true");
    }
}
