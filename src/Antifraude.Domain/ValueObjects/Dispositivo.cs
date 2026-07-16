namespace Antifraude.Domain.ValueObjects;

public sealed record Dispositivo
{
    public string Fingerprint { get; }
    public string Ip { get; }
    public string UserAgent { get; }

    public Dispositivo(string fingerprint, string ip, string userAgent)
    {
        if (string.IsNullOrWhiteSpace(fingerprint))
            throw new ArgumentException("Fingerprint do dispositivo é obrigatório.", nameof(fingerprint));
        if (string.IsNullOrWhiteSpace(ip))
            throw new ArgumentException("IP do dispositivo é obrigatório.", nameof(ip));

        Fingerprint = fingerprint;
        Ip = ip;
        UserAgent = userAgent ?? string.Empty;
    }
}
