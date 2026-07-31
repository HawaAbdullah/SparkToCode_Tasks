
using EFCoreTask2.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreTask2;

public class ProjectContext : DbContext
{
    //1-Register models 
    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<UserPhoneNo> UserPhoneNos { get; set; }
    public DbSet<Review> Reviews { get; set; }
    
    //connect to databse
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(
            "Server=localhost,1433;Database=MyDatabase;User Id=sa;Password=HawaAlhadi2001;TrustServerCertificate=True;"
        ); }
    
    
}