using Antifraude.Domain.Common;
using Antifraude.Domain.Enums;
using Antifraude.Domain.Eventos;
using Antifraude.Domain.Regras;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Domain.Entidades;

/// <summary>Aggregate root: representa uma transação submetida à análise antifraude.</summary>
public sealed class TransacaoAnalisada : EntidadeBase
{
    private readonly List<RegraDisparada> _regrasDisparadas = new();

    public Guid Id { get; }
    public Guid ClienteId { get; }
    public decimal Valor { get; }
    public string Moeda { get; }
    public Dispositivo Dispositivo { get; }
    public Localizacao Localizacao { get; }
    public DateTime DataHora { get; }
    public ScoreRisco? Score { get; private set; }
    public Decisao Decisao { get; private set; } = Decisao.Pendente;
    public IReadOnlyCollection<RegraDisparada> RegrasDisparadas => _regrasDisparadas.AsReadOnly();

    /// <summary>Reservado para materialização pelo EF Core (Infrastructure.Persistence).</summary>
    private TransacaoAnalisada()
    {
        Moeda = null!;
        Dispositivo = null!;
        Localizacao = null!;
    }

    private TransacaoAnalisada(
        Guid id,
        Guid clienteId,
        decimal valor,
        string moeda,
        Dispositivo dispositivo,
        Localizacao localizacao,
        DateTime dataHora)
    {
        if (valor <= 0)
            throw new ArgumentOutOfRangeException(nameof(valor), valor, "Valor da transação deve ser positivo.");
        if (string.IsNullOrWhiteSpace(moeda))
            throw new ArgumentException("Moeda é obrigatória.", nameof(moeda));

        Id = id;
        ClienteId = clienteId;
        Valor = valor;
        Moeda = moeda;
        Dispositivo = dispositivo;
        Localizacao = localizacao;
        DataHora = dataHora;
    }

    public static TransacaoAnalisada Criar(
        Guid clienteId,
        decimal valor,
        string moeda,
        Dispositivo dispositivo,
        Localizacao localizacao,
        DateTime dataHora) =>
        new(Guid.NewGuid(), clienteId, valor, moeda, dispositivo, localizacao, dataHora);

    /// <summary>Aplica o resultado do motor de regras, define a decisão e publica os eventos de domínio correspondentes.</summary>
    public void AplicarResultadoAnalise(ResultadoAnaliseRisco resultado)
    {
        Score = resultado.Score;
        Decisao = resultado.Decisao;

        _regrasDisparadas.Clear();
        _regrasDisparadas.AddRange(resultado.RegrasDisparadas);

        if (Decisao is Decisao.Negada or Decisao.RevisaoManual)
        {
            AdicionarEvento(new TransacaoSinalizadaComoSuspeitaEvent(Id, ClienteId, resultado.Score, DateTime.UtcNow));
        }

        if (_regrasDisparadas.Any(r => r.Tipo == TipoRegra.VelocidadeTransacoes))
        {
            AdicionarEvento(new LimiteDeVelocidadeExcedidoEvent(ClienteId, DateTime.UtcNow));
        }

        if (_regrasDisparadas.Any(r => r.Tipo == TipoRegra.NovoDispositivo))
        {
            AdicionarEvento(new NovoDispositivoDetectadoEvent(ClienteId, Dispositivo.Fingerprint, DateTime.UtcNow));
        }
    }
}
