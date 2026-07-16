using Antifraude.Domain.Entidades;
using Antifraude.Domain.Portas;
using Antifraude.Domain.Enums;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Domain.Regras;

/// <summary>Executa todas as regras antifraude, soma os pesos disparados e decide o resultado com base em thresholds.</summary>
public sealed class MotorDeRegras : IMotorDeRegras
{
    private readonly IReadOnlyCollection<IRegraAntifraude> _regras;
    private readonly LimiaresDecisao _limiares;

    public MotorDeRegras(IEnumerable<IRegraAntifraude> regras, LimiaresDecisao? limiares = null)
    {
        _regras = regras.ToList().AsReadOnly();
        _limiares = limiares ?? LimiaresDecisao.Padrao;
    }

    public async Task<ResultadoAnaliseRisco> ExecutarAsync(
        TransacaoAnalisada transacao,
        PerfilRisco perfil,
        CancellationToken cancellationToken = default)
    {
        var regrasDisparadas = new List<RegraDisparada>();

        foreach (var regra in _regras)
        {
            var disparada = await regra.AvaliarAsync(transacao, perfil, cancellationToken);
            if (disparada is not null)
                regrasDisparadas.Add(disparada);
        }

        var pesoTotal = regrasDisparadas.Sum(r => r.Peso);
        var score = ScoreRisco.Criar(Math.Min(pesoTotal, 100));

        var decisao = score.Valor switch
        {
            var v when v >= _limiares.ScoreMinimoNegacao => Decisao.Negada,
            var v when v >= _limiares.ScoreMinimoRevisaoManual => Decisao.RevisaoManual,
            _ => Decisao.Aprovada,
        };

        return new ResultadoAnaliseRisco(score, regrasDisparadas.AsReadOnly(), decisao);
    }
}
