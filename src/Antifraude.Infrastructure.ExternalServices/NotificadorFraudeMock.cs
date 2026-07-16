using Antifraude.Application.Portas;
using Antifraude.Domain.Eventos;
using Microsoft.Extensions.Logging;

namespace Antifraude.Infrastructure.ExternalServices;

/// <summary>Implementação mockada de notificação (loga o alerta); trocar por e-mail/fila/webhook real depois.</summary>
public sealed class NotificadorFraudeMock : INotificadorFraude
{
    private readonly ILogger<NotificadorFraudeMock> _logger;

    public NotificadorFraudeMock(ILogger<NotificadorFraudeMock> logger) => _logger = logger;

    public Task NotificarAsync(TransacaoSinalizadaComoSuspeitaEvent evento, CancellationToken cancellationToken = default)
    {
        _logger.LogWarning(
            "Transação {TransacaoId} do cliente {ClienteId} sinalizada como suspeita (score {Score}) em {OcorridoEm:u}.",
            evento.TransacaoId, evento.ClienteId, evento.Score.Valor, evento.OcorridoEm);

        return Task.CompletedTask;
    }
}
