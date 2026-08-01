using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Z3.DataAccess.Database;

namespace Z3.DataAccess;

public class BopeDbContextFactory : IDesignTimeDbContextFactory<BopeDbContext>
{
    public BopeDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                          ?? "development";

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile(
                $"appsettings.{environment}.json",
                optional: true)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<BopeDbContext>();

        optionsBuilder.UseSqlServer(
            configuration.GetConnectionString("DB"));

        return new BopeDbContext(optionsBuilder.Options);
    }
}