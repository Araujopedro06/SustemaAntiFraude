using Antifraude.Domain.ValueObjects;

namespace Antifraude.Application.Portas;

/// <summary>Porta de saída: resolve a localização geográfica a partir do IP do dispositivo (nunca confiar em coordenadas enviadas pelo cliente).</summary>
public interface IServicoGeolocalizacao
{
    Task<Localizacao> ResolverLocalizacaoAsync(string enderecoIp, CancellationToken cancellationToken = default);
}
