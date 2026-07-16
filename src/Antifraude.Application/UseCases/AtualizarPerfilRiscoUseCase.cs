using Antifraude.Application.Dtos;
using Antifraude.Domain.Entidades;
using Antifraude.Domain.Portas;

namespace Antifraude.Application.UseCases;

/// <summary>Reconstrói o perfil de risco de um cliente a partir de todo o histórico de transações já analisadas.</summary>
public sealed class AtualizarPerfilRiscoUseCase
{
    private const int QuantidadeMaximaHistorico = 200;

    private readonly IRepositorioTransacao _repositorioTransacao;
    private readonly IRepositorioPerfilRisco _repositorioPerfilRisco;

    public AtualizarPerfilRiscoUseCase(
        IRepositorioTransacao repositorioTransacao,
        IRepositorioPerfilRisco repositorioPerfilRisco)
    {
        _repositorioTransacao = repositorioTransacao;
        _repositorioPerfilRisco = repositorioPerfilRisco;
    }

    public async Task<PerfilRiscoDto> ExecutarAsync(Guid clienteId, CancellationToken cancellationToken = default)
    {
        var historico = await _repositorioTransacao.ObterHistoricoPorClienteAsync(
            clienteId, QuantidadeMaximaHistorico, cancellationToken);

        var perfil = PerfilRisco.NovoPerfil(clienteId);
        foreach (var transacao in historico.OrderBy(t => t.DataHora))
        {
            perfil.RegistrarTransacao(transacao);
        }

        await _repositorioPerfilRisco.SalvarAsync(perfil, cancellationToken);

        return new PerfilRiscoDto(
            perfil.ClienteId,
            perfil.ValorMedioTransacoes,
            perfil.DispositivosConhecidos.Count,
            perfil.PaisesUsuais.Count,
            perfil.UltimaTransacaoEm);
    }
}
