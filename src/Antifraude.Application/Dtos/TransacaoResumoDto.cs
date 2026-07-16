namespace Antifraude.Application.Dtos;

public sealed record TransacaoResumoDto(
    Guid Id,
    Guid ClienteId,
    decimal Valor,
    string Moeda,
    DateTime DataHora,
    int? Score,
    string Decisao,
    IReadOnlyCollection<string> RegrasDisparadas);
