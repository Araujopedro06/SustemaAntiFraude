using Antifraude.Domain.Portas;
using StackExchange.Redis;

namespace Antifraude.Infrastructure.Cache;

/// <summary>Janela deslizante aproximada por contador com expiração (INCR + EXPIRE) no Redis.</summary>
public sealed class RedisVelocityChecker : IVelocityChecker
{
    private const string PrefixoChave = "antifraude:velocity:";

    private readonly IConnectionMultiplexer _conexao;

    public RedisVelocityChecker(IConnectionMultiplexer conexao) => _conexao = conexao;

    public async Task<int> RegistrarEContarAsync(Guid clienteId, TimeSpan janela, CancellationToken cancellationToken = default)
    {
        var db = _conexao.GetDatabase();
        var chave = $"{PrefixoChave}{clienteId:N}";

        var contagem = await db.StringIncrementAsync(chave);
        if (contagem == 1)
        {
            await db.KeyExpireAsync(chave, janela);
        }

        return (int)contagem;
    }
}
