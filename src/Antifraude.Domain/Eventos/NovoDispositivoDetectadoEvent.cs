using Antifraude.Domain.Common;

namespace Antifraude.Domain.Eventos;

public sealed record NovoDispositivoDetectadoEvent(
    Guid ClienteId,
    string Fingerprint,
    DateTime OcorridoEm) : IDomainEvent;
