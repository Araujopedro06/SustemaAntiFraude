using Antifraude.Domain.Enums;
using Antifraude.Domain.Regras;
using Antifraude.Domain.ValueObjects;
using Moq;
using Xunit;

namespace Antifraude.Tests.Regras;

public class MotorDeRegrasTests
{
    private static Mock<IRegraAntifraude> CriarRegraQueDispara(TipoRegra tipo, int peso)
    {
        var mock = new Mock<IRegraAntifraude>();
        mock.SetupGet(r => r.Tipo).Returns(tipo);
        mock.SetupGet(r => r.Peso).Returns(peso);
        mock
            .Setup(r => r.AvaliarAsync(It.IsAny<Domain.Entidades.TransacaoAnalisada>(), It.IsAny<Domain.Entidades.PerfilRisco>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RegraDisparada(tipo, tipo.ToString(), peso, "disparou"));
        return mock;
    }

    private static Mock<IRegraAntifraude> CriarRegraQueNaoDispara(TipoRegra tipo, int peso)
    {
        var mock = new Mock<IRegraAntifraude>();
        mock.SetupGet(r => r.Tipo).Returns(tipo);
        mock.SetupGet(r => r.Peso).Returns(peso);
        mock
            .Setup(r => r.AvaliarAsync(It.IsAny<Domain.Entidades.TransacaoAnalisada>(), It.IsAny<Domain.Entidades.PerfilRisco>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((RegraDisparada?)null);
        return mock;
    }

    [Fact]
    public async Task SomaOsPesosDasRegrasDisparadasEIgnoraAsQueNaoDispararam()
    {
        var regras = new[]
        {
            CriarRegraQueDispara(TipoRegra.LimiteValor, 30).Object,
            CriarRegraQueNaoDispara(TipoRegra.NovoDispositivo, 20).Object,
        };

        var motor = new MotorDeRegras(regras);
        var resultado = await motor.ExecutarAsync(Fabricas.Transacao(), Fabricas.PerfilNovo());

        Assert.Equal(30, resultado.Score.Valor);
        Assert.Single(resultado.RegrasDisparadas);
    }

    [Fact]
    public async Task DecisaoEAprovada_QuandoScoreAbaixoDoLimiarDeRevisao()
    {
        var regras = new[] { CriarRegraQueDispara(TipoRegra.NovoDispositivo, 20).Object };

        var motor = new MotorDeRegras(regras);
        var resultado = await motor.ExecutarAsync(Fabricas.Transacao(), Fabricas.PerfilNovo());

        Assert.Equal(Decisao.Aprovada, resultado.Decisao);
    }

    [Fact]
    public async Task DecisaoERevisaoManual_QuandoScoreNaFaixaIntermediaria()
    {
        var regras = new[] { CriarRegraQueDispara(TipoRegra.NovoDispositivo, 50).Object };

        var motor = new MotorDeRegras(regras);
        var resultado = await motor.ExecutarAsync(Fabricas.Transacao(), Fabricas.PerfilNovo());

        Assert.Equal(Decisao.RevisaoManual, resultado.Decisao);
    }

    [Fact]
    public async Task DecisaoENegada_QuandoScoreAtingeOLimiar()
    {
        var regras = new[]
        {
            CriarRegraQueDispara(TipoRegra.MudancaGeografica, 50).Object,
            CriarRegraQueDispara(TipoRegra.VelocidadeTransacoes, 40).Object,
        };

        var motor = new MotorDeRegras(regras);
        var resultado = await motor.ExecutarAsync(Fabricas.Transacao(), Fabricas.PerfilNovo());

        Assert.Equal(Decisao.Negada, resultado.Decisao);
    }

    [Fact]
    public async Task ScoreNuncaUltrapassa100_MesmoComSomaDePesosMaiorQueIsso()
    {
        var regras = new[]
        {
            CriarRegraQueDispara(TipoRegra.MudancaGeografica, 50).Object,
            CriarRegraQueDispara(TipoRegra.VelocidadeTransacoes, 40).Object,
            CriarRegraQueDispara(TipoRegra.LimiteValor, 30).Object,
        };

        var motor = new MotorDeRegras(regras);
        var resultado = await motor.ExecutarAsync(Fabricas.Transacao(), Fabricas.PerfilNovo());

        Assert.Equal(100, resultado.Score.Valor);
    }
}
