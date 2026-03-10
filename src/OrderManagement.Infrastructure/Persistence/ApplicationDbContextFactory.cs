using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OrderManagement.Infrastructure.Persistence;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=LAPTOP-GC770A11\\SQLEXPRESS;Database=OrderManagementDb;User Id=Harsha9579;Password=Harsha@9579;TrustServerCertificate=True;",
            o => o.MigrationsAssembly("OrderManagement.Infrastructure")
        );

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}