namespace Antifraude.Domain.ValueObjects;

public sealed record Localizacao
{
    public double Latitude { get; }
    public double Longitude { get; }
    public string Pais { get; }

    public Localizacao(double latitude, double longitude, string pais)
    {
        if (latitude is < -90 or > 90)
            throw new ArgumentOutOfRangeException(nameof(latitude), latitude, "Latitude deve estar entre -90 e 90.");
        if (longitude is < -180 or > 180)
            throw new ArgumentOutOfRangeException(nameof(longitude), longitude, "Longitude deve estar entre -180 e 180.");
        if (string.IsNullOrWhiteSpace(pais))
            throw new ArgumentException("País é obrigatório.", nameof(pais));

        Latitude = latitude;
        Longitude = longitude;
        Pais = pais;
    }

    /// <summary>Distância aproximada em quilômetros usando a fórmula de Haversine.</summary>
    public double CalcularDistanciaKm(Localizacao outra)
    {
        const double raioTerraKm = 6371.0;

        var dLat = GrausParaRadianos(outra.Latitude - Latitude);
        var dLon = GrausParaRadianos(outra.Longitude - Longitude);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(GrausParaRadianos(Latitude)) * Math.Cos(GrausParaRadianos(outra.Latitude)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return raioTerraKm * c;
    }

    private static double GrausParaRadianos(double graus) => graus * Math.PI / 180.0;
}
