using Antifraude.Application.Dtos;
using Antifraude.Domain.Portas;

namespace Antifraude.Application.UseCases;

public sealed class ConsultarHistoricoTransacaoUseCase
{
    private readonly IRepositorioTransacao _repositorioTransacao;

    public ConsultarHistoricoTransacaoUseCase(IRepositorioTransacao repositorioTransacao) =>
        _repositorioTransacao = repositorioTransacao;

    public async Task<IReadOnlyCollection<TransacaoResumoDto>> ExecutarAsync(
        Guid clienteId,
        int quantidade = 50,
        CancellationToken cancellationToken = default)
    {
        var historico = await _repositorioTransacao.ObterHistoricoPorClienteAsync(clienteId, quantidade, cancellationToken);

        return historico
            .Select(t => new TransacaoResumoDto(
                t.Id,
                t.ClienteId,
                t.Valor,
                t.Moeda,
                t.DataHora,
                t.Score?.Valor,
                t.Decisao.ToString(),
                t.RegrasDisparadas.Select(r => r.Nome).ToList()))
            .ToList();
    }
}
