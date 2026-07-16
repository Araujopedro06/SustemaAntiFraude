using Antifraude.Domain.Entidades;
using Antifraude.Domain.Enums;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Domain.Regras;

/// <summary>Sinaliza quando o fingerprint do dispositivo nunca foi visto para aquele cliente.</summary>
public sealed class RegraNovoDispositivo : IRegraAntifraude
{
    public TipoRegra Tipo => TipoRegra.NovoDispositivo;
    public string Nome => "Novo Dispositivo";
    public int Peso { get; }

    public RegraNovoDispositivo(int peso = 20) => Peso = peso;

    public Task<RegraDisparada?> AvaliarAsync(
        TransacaoAnalisada transacao,
        PerfilRisco perfil,
        CancellationToken cancellationToken = default)
    {
        if (perfil.DispositivoConhecido(transacao.Dispositivo.Fingerprint))
            return Task.FromResult<RegraDisparada?>(null);

        var regra = new RegraDisparada(Tipo, Nome, Peso,
            $"Fingerprint {transacao.Dispositivo.Fingerprint} nunca foi visto para este cliente.");

        return Task.FromResult<RegraDisparada?>(regra);
    }
}
