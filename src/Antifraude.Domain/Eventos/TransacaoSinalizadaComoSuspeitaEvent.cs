using Antifraude.Domain.Common;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Domain.Eventos;

public sealed record TransacaoSinalizadaComoSuspeitaEvent(
    Guid TransacaoId,
    Guid ClienteId,
    ScoreRisco Score,
    DateTime OcorridoEm) : IDomainEvent;
