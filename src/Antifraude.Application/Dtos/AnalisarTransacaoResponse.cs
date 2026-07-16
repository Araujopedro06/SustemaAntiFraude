namespace Antifraude.Application.Dtos;

public sealed record AnalisarTransacaoResponse(
    Guid TransacaoId,
    string Decisao,
    int Score,
    int? ScoreExterno,
    IReadOnlyCollection<RegraDisparadaDto> RegrasDisparadas);
