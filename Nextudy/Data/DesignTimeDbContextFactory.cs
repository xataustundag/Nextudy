using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Nextudy.Data;

/// <summary>
/// Used only by "dotnet ef" tooling (e.g. adding migrations). Uses ConnectionStrings__DefaultConnection when set;
/// otherwise a placeholder, which is fine because generating a migration does not connect to the database.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                 ?? "Host=localhost;Port=5433;Database=nextudy_local;Username=nextudy_demo";
        return new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(cs).Options);
    }
}
