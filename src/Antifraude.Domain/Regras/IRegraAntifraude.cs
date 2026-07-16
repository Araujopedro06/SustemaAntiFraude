using Antifraude.Domain.Entidades;
using Antifraude.Domain.Enums;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Domain.Regras;

public interface IRegraAntifraude
{
    TipoRegra Tipo { get; }
    string Nome { get; }
    int Peso { get; }

    Task<RegraDisparada?> AvaliarAsync(
        TransacaoAnalisada transacao,
        PerfilRisco perfil,
        CancellationToken cancellationToken = default);
}
