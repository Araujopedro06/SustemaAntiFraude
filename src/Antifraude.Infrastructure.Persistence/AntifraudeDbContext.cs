using Antifraude.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Antifraude.Infrastructure.Persistence;

public sealed class AntifraudeDbContext : DbContext
{
    public AntifraudeDbContext(DbContextOptions<AntifraudeDbContext> options) : base(options)
    {
    }

    public DbSet<TransacaoAnalisada> Transacoes => Set<TransacaoAnalisada>();
    public DbSet<PerfilRisco> PerfisRisco => Set<PerfilRisco>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AntifraudeDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
