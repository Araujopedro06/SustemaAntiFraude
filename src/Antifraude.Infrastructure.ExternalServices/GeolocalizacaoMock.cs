using Antifraude.Application.Portas;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Infrastructure.ExternalServices;

/// <summary>Implementação mockada de geolocalização por IP, pronta para ser trocada por um provedor real via HttpClientFactory.</summary>
public sealed class GeolocalizacaoMock : IServicoGeolocalizacao
{
    private static readonly (string Pais, double Lat, double Lon)[] PaisesConhecidos =
    [
        ("BR", -23.5505, -46.6333),
        ("US", 40.7128, -74.0060),
        ("PT", 38.7223, -9.1393),
        ("AR", -34.6037, -58.3816),
        ("JP", 35.6762, 139.6503),
    ];

    private readonly HttpClient _httpClient;

    public GeolocalizacaoMock(IHttpClientFactory httpClientFactory) =>
        _httpClient = httpClientFactory.CreateClient("Geolocalizacao");

    public Task<Localizacao> ResolverLocalizacaoAsync(string enderecoIp, CancellationToken cancellationToken = default)
    {
        // TODO: substituir por chamada real via _httpClient a um provedor de geolocalização por IP.
        var indice = Math.Abs(HashEstavel(enderecoIp)) % PaisesConhecidos.Length;
        var (pais, lat, lon) = PaisesConhecidos[indice];

        return Task.FromResult(new Localizacao(lat, lon, pais));
    }

    private static int HashEstavel(string valor)
    {
        unchecked
        {
            var hash = 17;
            foreach (var c in valor)
                hash = hash * 31 + c;
            return hash;
        }
    }
}
