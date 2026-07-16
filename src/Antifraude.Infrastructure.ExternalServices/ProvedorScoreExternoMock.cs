using Antifraude.Application.Portas;

namespace Antifraude.Infrastructure.ExternalServices;

/// <summary>Implementação mockada de um bureau de score externo, pronta para ser trocada por integração real via HttpClientFactory.</summary>
public sealed class ProvedorScoreExternoMock : IProvedorScoreExterno
{
    private readonly HttpClient _httpClient;

    public ProvedorScoreExternoMock(IHttpClientFactory httpClientFactory) =>
        _httpClient = httpClientFactory.CreateClient("ScoreExterno");

    public Task<int?> ObterScoreComplementarAsync(Guid clienteId, CancellationToken cancellationToken = default)
    {
        // TODO: substituir por chamada real via _httpClient a um bureau de risco externo.
        var scoreSimulado = Math.Abs(clienteId.GetHashCode()) % 101;
        return Task.FromResult<int?>(scoreSimulado);
    }
}
