namespace Antifraude.Domain.Regras;

/// <summary>Thresholds de score que definem a decisão final. Configuráveis por ambiente/tenant.</summary>
public sealed record LimiaresDecisao(int ScoreMinimoNegacao = 70, int ScoreMinimoRevisaoManual = 40)
{
    public static LimiaresDecisao Padrao { get; } = new();
}
