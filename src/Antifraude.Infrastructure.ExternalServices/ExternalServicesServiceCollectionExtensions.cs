using Antifraude.Application.Portas;
using Microsoft.Extensions.DependencyInjection;

namespace Antifraude.Infrastructure.ExternalServices;

public static class ExternalServicesServiceCollectionExtensions
{
    public static IServiceCollection AdicionarExternalServices(this IServiceCollection services)
    {
        services.AddHttpClient("Geolocalizacao");
        services.AddHttpClient("ScoreExterno");

        services.AddSingleton<IServicoGeolocalizacao, GeolocalizacaoMock>();
        services.AddSingleton<IProvedorScoreExterno, ProvedorScoreExternoMock>();
        services.AddSingleton<INotificadorFraude, NotificadorFraudeMock>();

        return services;
    }
}
