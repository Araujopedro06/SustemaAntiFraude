using Antifraude.Domain.Entidades;
using Antifraude.Domain.Enums;
using Antifraude.Domain.Portas;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Domain.Regras;

/// <summary>Sinaliza quando o cliente excede um número de transações em uma janela deslizante de tempo.</summary>
public sealed class RegraVelocidadeTransacoes : IRegraAntifraude
{
    private readonly IVelocityChecker _velocityChecker;
    private readonly int _limiteTransacoes;
    private readonly TimeSpan _janela;

    public TipoRegra Tipo => TipoRegra.VelocidadeTransacoes;
    public string Nome => "Velocidade de Transações";
    public int Peso { get; }

    public RegraVelocidadeTransacoes(
        IVelocityChecker velocityChecker,
        int limiteTransacoes = 5,
        TimeSpan? janela = null,
        int peso = 40)
    {
        _velocityChecker = velocityChecker;
        _limiteTransacoes = limiteTransacoes;
        _janela = janela ?? TimeSpan.FromMinutes(10);
        Peso = peso;
    }

    public async Task<RegraDisparada?> AvaliarAsync(
        TransacaoAnalisada transacao,
        PerfilRisco perfil,
        CancellationToken cancellationToken = default)
    {
        var quantidade = await _velocityChecker.RegistrarEContarAsync(transacao.ClienteId, _janela, cancellationToken);
        if (quantidade <= _limiteTransacoes)
            return null;

        return new RegraDisparada(Tipo, Nome, Peso,
            $"{quantidade} transações em {_janela.TotalMinutes:F0} minutos (limite: {_limiteTransacoes}).");
    }
}
