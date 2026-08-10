using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FitHub.Infrastructure.Database
{
    /// <summary>
    /// Used only by `dotnet ef` design-time tooling, which resolves this factory
    /// directly and never runs Program.cs — so it must build its own configuration
    /// instead of hardcoding a connection string. Reads the same appsettings files
    /// and environment variable overrides (e.g. ConnectionStrings__Main) the real
    /// app uses, falling back to the LocalDB default only if nothing else is set.
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DatabaseContext>
    {
        public DatabaseContext CreateDbContext(string[] args)
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
                ?? "Development";

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(AppContext.BaseDirectory))
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuration.GetConnectionString("Main")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=FitHubDb;Trusted_Connection=True;";

            var optionsBuilder = new DbContextOptionsBuilder<DatabaseContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new DatabaseContext(optionsBuilder.Options, TimeProvider.System);
        }
    }
}
