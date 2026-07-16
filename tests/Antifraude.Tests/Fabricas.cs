using Antifraude.Domain.Entidades;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Tests;

internal static class Fabricas
{
    public static Dispositivo Dispositivo(string fingerprint = "fp-1") =>
        new(fingerprint, "203.0.113.10", "UA/1.0");

    public static Localizacao SaoPaulo => new(-23.5505, -46.6333, "BR");

    public static Localizacao Toquio => new(35.6762, 139.6503, "JP");

    public static TransacaoAnalisada Transacao(
        Guid? clienteId = null,
        decimal valor = 100m,
        Dispositivo? dispositivo = null,
        Localizacao? localizacao = null,
        DateTime? dataHora = null) =>
        TransacaoAnalisada.Criar(
            clienteId ?? Guid.NewGuid(),
            valor,
            "BRL",
            dispositivo ?? Dispositivo(),
            localizacao ?? SaoPaulo,
            dataHora ?? new DateTime(2026, 7, 6, 10, 0, 0, DateTimeKind.Utc));

    public static PerfilRisco PerfilNovo(Guid? clienteId = null) =>
        PerfilRisco.NovoPerfil(clienteId ?? Guid.NewGuid());

    public static PerfilRisco PerfilComHistorico(
        Guid? clienteId = null,
        decimal valorMedioTransacoes = 100m,
        IEnumerable<string>? dispositivosConhecidos = null,
        IEnumerable<string>? paisesUsuais = null,
        IEnumerable<int>? horariosUsuais = null,
        Localizacao? ultimaLocalizacao = null,
        DateTime? ultimaTransacaoEm = null) =>
        PerfilRisco.Restaurar(
            clienteId ?? Guid.NewGuid(),
            valorMedioTransacoes,
            dispositivosConhecidos ?? [],
            paisesUsuais ?? [],
            horariosUsuais ?? [],
            ultimaLocalizacao,
            ultimaTransacaoEm);
}
