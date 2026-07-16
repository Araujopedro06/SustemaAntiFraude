using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Antifraude.Infrastructure.Persistence;

/// <summary>Usado apenas pelas ferramentas de design-time do EF Core (dotnet ef migrations/database update).</summary>
public sealed class AntifraudeDbContextFactory : IDesignTimeDbContextFactory<AntifraudeDbContext>
{
    public AntifraudeDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AntifraudeDbContext>();
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Antifraude;Trusted_Connection=True;TrustServerCertificate=True;");

        return new AntifraudeDbContext(optionsBuilder.Options);
    }
}
