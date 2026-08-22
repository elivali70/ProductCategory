namespace ProductCategory.Models.DAL;
    using Microsoft.EntityFrameworkCore;
using ProductCategory.Models.Entity;

public class DBContext :DbContext
    {
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=;Database=ProductCategoryDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;");
    }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<User> Users { get; set; }  
    }
