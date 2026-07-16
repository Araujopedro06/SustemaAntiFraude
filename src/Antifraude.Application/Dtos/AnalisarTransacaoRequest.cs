namespace Antifraude.Application.Dtos;

public sealed record AnalisarTransacaoRequest(
    Guid ClienteId,
    decimal Valor,
    string Moeda,
    string DispositivoFingerprint,
    string DispositivoIp,
    string? DispositivoUserAgent,
    DateTime? DataHora);
