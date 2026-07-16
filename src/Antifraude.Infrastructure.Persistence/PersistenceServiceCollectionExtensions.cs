using Antifraude.Domain.Portas;
using Antifraude.Infrastructure.Persistence.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Antifraude.Infrastructure.Persistence;

public static class PersistenceServiceCollectionExtensions
{
    public static IServiceCollection AdicionarPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AntifraudeDb")
            ?? throw new InvalidOperationException("Connection string 'AntifraudeDb' não configurada.");

        services.AddDbContext<AntifraudeDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IRepositorioTransacao, RepositorioTransacao>();
        services.AddScoped<IRepositorioPerfilRisco, RepositorioPerfilRisco>();

        return services;
    }
}
