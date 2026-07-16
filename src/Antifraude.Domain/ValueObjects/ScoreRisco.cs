using Antifraude.Domain.Enums;
using Antifraude.Domain.Regras;

namespace Antifraude.Domain.ValueObjects;

public sealed record ScoreRisco
{
    public int Valor { get; }

    private ScoreRisco(int valor) => Valor = valor;

    public static ScoreRisco Criar(int valor)
    {
        if (valor is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(valor), valor, "O score de risco deve estar entre 0 e 100.");

        return new ScoreRisco(valor);
    }

    public static ScoreRisco Zero { get; } = new(0);

    public NivelRisco Nivel(LimiaresDecisao limiares) => Valor switch
    {
        var v when v >= limiares.ScoreMinimoNegacao => NivelRisco.Alto,
        var v when v >= limiares.ScoreMinimoRevisaoManual => NivelRisco.Medio,
        _ => NivelRisco.Baixo,
    };
}
