using Antifraude.Domain.Portas;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Antifraude.Infrastructure.Cache;

public static class CacheServiceCollectionExtensions
{
    public static IServiceCollection AdicionarCache(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("Connection string 'Redis' não configurada.");

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(connectionString));
        services.AddSingleton<IVelocityChecker, RedisVelocityChecker>();

        return services;
    }
}
