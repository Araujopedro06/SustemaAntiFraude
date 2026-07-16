using Antifraude.Domain.Entidades;
using Antifraude.Domain.Regras;

namespace Antifraude.Domain.Portas;

public interface IMotorDeRegras
{
    Task<ResultadoAnaliseRisco> ExecutarAsync(
        TransacaoAnalisada transacao,
        PerfilRisco perfil,
        CancellationToken cancellationToken = default);
}
