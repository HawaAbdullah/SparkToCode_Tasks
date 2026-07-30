using EFCoreProjectt.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreProjectt;

public class ProjectContext :DbContext
{
    //first --> Regester models
     public DbSet<Employee> employees { get; set; }
     public DbSet<Department> departments { get; set; }
     
    //secound --> connect to database
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(
            "Server=localhost,1433;Database=MyDatabase;User Id=sa;Password=HawaAlhadi2001;TrustServerCertificate=True;"
        ); }

}