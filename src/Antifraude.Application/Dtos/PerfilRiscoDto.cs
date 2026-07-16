namespace Antifraude.Application.Dtos;

public sealed record PerfilRiscoDto(
    Guid ClienteId,
    decimal ValorMedioTransacoes,
    int QuantidadeDispositivosConhecidos,
    int QuantidadePaisesUsuais,
    DateTime? UltimaTransacaoEm);
