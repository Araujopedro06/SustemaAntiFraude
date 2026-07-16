using Antifraude.Domain.Entidades;
using Antifraude.Domain.Enums;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Domain.Regras;

/// <summary>Sinaliza transações com valor muito acima da média histórica do cliente.</summary>
public sealed class RegraLimiteValor : IRegraAntifraude
{
    private readonly decimal _multiplicadorLimite;

    public TipoRegra Tipo => TipoRegra.LimiteValor;
    public string Nome => "Limite de Valor";
    public int Peso { get; }

    public RegraLimiteValor(int peso = 30, decimal multiplicadorLimite = 3m)
    {
        Peso = peso;
        _multiplicadorLimite = multiplicadorLimite;
    }

    public Task<RegraDisparada?> AvaliarAsync(
        TransacaoAnalisada transacao,
        PerfilRisco perfil,
        CancellationToken cancellationToken = default)
    {
        if (perfil.ValorMedioTransacoes <= 0)
            return Task.FromResult<RegraDisparada?>(null);

        var limite = perfil.ValorMedioTransacoes * _multiplicadorLimite;
        if (transacao.Valor <= limite)
            return Task.FromResult<RegraDisparada?>(null);

        var regra = new RegraDisparada(Tipo, Nome, Peso,
            $"Valor {transacao.Valor:F2} excede {_multiplicadorLimite:F0}x a média histórica ({perfil.ValorMedioTransacoes:F2}).");

        return Task.FromResult<RegraDisparada?>(regra);
    }
}
