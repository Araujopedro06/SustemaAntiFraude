using Antifraude.Domain.Eventos;

namespace Antifraude.Application.Portas;

/// <summary>Porta de saída: notifica sistemas externos (e-mail, fila, webhook) quando uma transação é sinalizada.</summary>
public interface INotificadorFraude
{
    Task NotificarAsync(TransacaoSinalizadaComoSuspeitaEvent evento, CancellationToken cancellationToken = default);
}
