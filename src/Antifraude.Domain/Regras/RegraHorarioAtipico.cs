using Antifraude.Domain.Entidades;
using Antifraude.Domain.Enums;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Domain.Regras;

/// <summary>Sinaliza transações em horários fora do padrão usual do cliente.</summary>
public sealed class RegraHorarioAtipico : IRegraAntifraude
{
    private readonly int _minimoAmostrasParaPadrao;

    public TipoRegra Tipo => TipoRegra.HorarioAtipico;
    public string Nome => "Horário Atípico";
    public int Peso { get; }

    public RegraHorarioAtipico(int peso = 15, int minimoAmostrasParaPadrao = 5)
    {
        Peso = peso;
        _minimoAmostrasParaPadrao = minimoAmostrasParaPadrao;
    }

    public Task<RegraDisparada?> AvaliarAsync(
        TransacaoAnalisada transacao,
        PerfilRisco perfil,
        CancellationToken cancellationToken = default)
    {
        if (perfil.HorariosUsuais.Count < _minimoAmostrasParaPadrao)
            return Task.FromResult<RegraDisparada?>(null);

        if (perfil.HorarioUsual(transacao.DataHora.Hour))
            return Task.FromResult<RegraDisparada?>(null);

        var regra = new RegraDisparada(Tipo, Nome, Peso,
            $"Horário {transacao.DataHora:HH:mm} foge do padrão usual do cliente.");

        return Task.FromResult<RegraDisparada?>(regra);
    }
}
