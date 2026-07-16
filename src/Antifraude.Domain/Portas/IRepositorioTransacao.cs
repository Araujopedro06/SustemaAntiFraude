using Antifraude.Domain.Entidades;

namespace Antifraude.Domain.Portas;

public interface IRepositorioTransacao
{
    Task AdicionarAsync(TransacaoAnalisada transacao, CancellationToken cancellationToken = default);

    Task<TransacaoAnalisada?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TransacaoAnalisada>> ObterHistoricoPorClienteAsync(
        Guid clienteId,
        int quantidade = 50,
        CancellationToken cancellationToken = default);
}
