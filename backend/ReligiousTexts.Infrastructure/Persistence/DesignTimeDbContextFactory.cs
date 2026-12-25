using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ReligiousTexts.Infrastructure.Persistence;

/// <summary>
/// Used by <c>dotnet ef migrations add</c> and <c>migrations script</c>, which need the model but no database. The
/// placeholder connection string has no credentials and points at a port where no database listens, so a tool command
/// that does try to connect (for example <c>migrations remove</c>) fails instead of reaching another PostgreSQL server
/// on this machine. Applying migrations goes through the Api's <c>migrate</c> command.
/// </summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args) => new(
        new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=127.0.0.1;Port=1;Database=religiontexts_design;Timeout=2")
            .UseSnakeCaseNamingConvention()
            .Options);
}
