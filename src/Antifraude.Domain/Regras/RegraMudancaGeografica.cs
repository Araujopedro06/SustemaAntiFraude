using Antifraude.Domain.Entidades;
using Antifraude.Domain.Enums;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Domain.Regras;

/// <summary>Sinaliza "viagem impossível": distância incompatível com o tempo decorrido entre transações.</summary>
public sealed class RegraMudancaGeografica : IRegraAntifraude
{
    private readonly double _velocidadeMaximaPlausivelKmH;

    public TipoRegra Tipo => TipoRegra.MudancaGeografica;
    public string Nome => "Mudança Geográfica Incompatível";
    public int Peso { get; }

    public RegraMudancaGeografica(int peso = 50, double velocidadeMaximaPlausivelKmH = 900.0)
    {
        Peso = peso;
        _velocidadeMaximaPlausivelKmH = velocidadeMaximaPlausivelKmH;
    }

    public Task<RegraDisparada?> AvaliarAsync(
        TransacaoAnalisada transacao,
        PerfilRisco perfil,
        CancellationToken cancellationToken = default)
    {
        if (perfil.UltimaLocalizacao is null || perfil.UltimaTransacaoEm is null)
            return Task.FromResult<RegraDisparada?>(null);

        var distanciaKm = perfil.UltimaLocalizacao.CalcularDistanciaKm(transacao.Localizacao);
        var horasDecorridas = (transacao.DataHora - perfil.UltimaTransacaoEm.Value).TotalHours;

        if (distanciaKm < 1 || horasDecorridas <= 0)
            return Task.FromResult<RegraDisparada?>(null);

        var velocidadeNecessariaKmH = distanciaKm / horasDecorridas;
        if (velocidadeNecessariaKmH <= _velocidadeMaximaPlausivelKmH)
            return Task.FromResult<RegraDisparada?>(null);

        var regra = new RegraDisparada(Tipo, Nome, Peso,
            $"Distância de {distanciaKm:F0}km em {horasDecorridas:F1}h implicaria velocidade de {velocidadeNecessariaKmH:F0}km/h.");

        return Task.FromResult<RegraDisparada?>(regra);
    }
}
