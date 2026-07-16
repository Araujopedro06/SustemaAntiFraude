using Antifraude.Domain.Common;

namespace Antifraude.Domain.Eventos;

public sealed record LimiteDeVelocidadeExcedidoEvent(
    Guid ClienteId,
    DateTime OcorridoEm) : IDomainEvent;
