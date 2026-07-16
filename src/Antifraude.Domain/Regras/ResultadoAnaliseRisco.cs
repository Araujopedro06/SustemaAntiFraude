using Antifraude.Domain.Enums;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Domain.Regras;

public sealed record ResultadoAnaliseRisco(
    ScoreRisco Score,
    IReadOnlyCollection<RegraDisparada> RegrasDisparadas,
    Decisao Decisao);
