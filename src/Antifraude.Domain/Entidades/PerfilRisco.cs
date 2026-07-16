using Antifraude.Domain.Common;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Domain.Entidades;

/// <summary>Histórico de comportamento do cliente usado como referência pelas regras antifraude.</summary>
public sealed class PerfilRisco : EntidadeBase
{
    public Guid ClienteId { get; }
    public decimal ValorMedioTransacoes { get; private set; }
    public Localizacao? UltimaLocalizacao { get; private set; }
    public DateTime? UltimaTransacaoEm { get; private set; }

    /// <summary>Precisa ser List&lt;T&gt; concreto (não ICollection/IReadOnlyCollection): é o único tipo que o
    /// materializador de primitive collections do EF Core 8 sabe popular.</summary>
    public List<string> DispositivosConhecidos { get; private set; }
    public List<string> PaisesUsuais { get; private set; }
    public List<int> HorariosUsuais { get; private set; }

    /// <summary>Reservado para materialização pelo EF Core (Infrastructure.Persistence).</summary>
    private PerfilRisco()
    {
        DispositivosConhecidos = [];
        PaisesUsuais = [];
        HorariosUsuais = [];
    }

    private PerfilRisco(
        Guid clienteId,
        decimal valorMedioTransacoes,
        IEnumerable<string> dispositivosConhecidos,
        IEnumerable<string> paisesUsuais,
        IEnumerable<int> horariosUsuais,
        Localizacao? ultimaLocalizacao,
        DateTime? ultimaTransacaoEm)
    {
        ClienteId = clienteId;
        ValorMedioTransacoes = valorMedioTransacoes;
        DispositivosConhecidos = dispositivosConhecidos.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        PaisesUsuais = paisesUsuais.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        HorariosUsuais = horariosUsuais.Distinct().ToList();
        UltimaLocalizacao = ultimaLocalizacao;
        UltimaTransacaoEm = ultimaTransacaoEm;
    }

    public static PerfilRisco NovoPerfil(Guid clienteId) =>
        new(clienteId, 0m, [], [], [], null, null);

    public static PerfilRisco Restaurar(
        Guid clienteId,
        decimal valorMedioTransacoes,
        IEnumerable<string> dispositivosConhecidos,
        IEnumerable<string> paisesUsuais,
        IEnumerable<int> horariosUsuais,
        Localizacao? ultimaLocalizacao,
        DateTime? ultimaTransacaoEm) =>
        new(clienteId, valorMedioTransacoes, dispositivosConhecidos, paisesUsuais, horariosUsuais, ultimaLocalizacao, ultimaTransacaoEm);

    public bool DispositivoConhecido(string fingerprint) =>
        DispositivosConhecidos.Contains(fingerprint, StringComparer.OrdinalIgnoreCase);

    public bool PaisUsual(string pais) =>
        PaisesUsuais.Contains(pais, StringComparer.OrdinalIgnoreCase);

    public bool HorarioUsual(int hora) => HorariosUsuais.Contains(hora);

    /// <summary>Atualiza o perfil com base em uma transação já analisada (média móvel simples).</summary>
    public void RegistrarTransacao(TransacaoAnalisada transacao)
    {
        ValorMedioTransacoes = ValorMedioTransacoes <= 0
            ? transacao.Valor
            : (ValorMedioTransacoes + transacao.Valor) / 2m;

        if (!DispositivoConhecido(transacao.Dispositivo.Fingerprint))
            DispositivosConhecidos.Add(transacao.Dispositivo.Fingerprint);

        if (!PaisUsual(transacao.Localizacao.Pais))
            PaisesUsuais.Add(transacao.Localizacao.Pais);

        if (!HorarioUsual(transacao.DataHora.Hour))
            HorariosUsuais.Add(transacao.DataHora.Hour);

        UltimaLocalizacao = transacao.Localizacao;
        UltimaTransacaoEm = transacao.DataHora;
    }
}
