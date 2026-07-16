using Antifraude.Domain.Regras;

namespace Antifraude.Api.Configuracao;

public sealed class OpcoesRegras
{
    public LimiaresDecisao LimiaresDecisao { get; init; } = LimiaresDecisao.Padrao;
    public OpcaoLimiteValor LimiteValor { get; init; } = new();
    public OpcaoVelocidadeTransacoes VelocidadeTransacoes { get; init; } = new();
    public OpcaoMudancaGeografica MudancaGeografica { get; init; } = new();
    public OpcaoNovoDispositivo NovoDispositivo { get; init; } = new();
    public OpcaoHorarioAtipico HorarioAtipico { get; init; } = new();
}

public sealed class OpcaoLimiteValor
{
    public int Peso { get; init; } = 30;
    public decimal MultiplicadorLimite { get; init; } = 3m;
}

public sealed class OpcaoVelocidadeTransacoes
{
    public int Peso { get; init; } = 40;
    public int LimiteTransacoes { get; init; } = 5;
    public int JanelaMinutos { get; init; } = 10;
}

public sealed class OpcaoMudancaGeografica
{
    public int Peso { get; init; } = 50;
    public double VelocidadeMaximaPlausivelKmH { get; init; } = 900.0;
}

public sealed class OpcaoNovoDispositivo
{
    public int Peso { get; init; } = 20;
}

public sealed class OpcaoHorarioAtipico
{
    public int Peso { get; init; } = 15;
    public int MinimoAmostrasParaPadrao { get; init; } = 5;
}
