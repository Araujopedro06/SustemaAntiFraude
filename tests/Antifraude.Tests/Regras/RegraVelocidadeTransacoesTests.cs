using Antifraude.Domain.Portas;
using Antifraude.Domain.Regras;
using Moq;
using Xunit;

namespace Antifraude.Tests.Regras;

public class RegraVelocidadeTransacoesTests
{
    [Fact]
    public async Task Dispara_QuandoQuantidadeExcedeLimite()
    {
        var velocityChecker = new Mock<IVelocityChecker>();
        velocityChecker
            .Setup(v => v.RegistrarEContarAsync(It.IsAny<Guid>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(6);

        var regra = new RegraVelocidadeTransacoes(velocityChecker.Object, limiteTransacoes: 5);
        var transacao = Fabricas.Transacao();
        var perfil = Fabricas.PerfilNovo();

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.NotNull(resultado);
    }

    [Fact]
    public async Task NaoDispara_QuandoQuantidadeDentroDoLimite()
    {
        var velocityChecker = new Mock<IVelocityChecker>();
        velocityChecker
            .Setup(v => v.RegistrarEContarAsync(It.IsAny<Guid>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(3);

        var regra = new RegraVelocidadeTransacoes(velocityChecker.Object, limiteTransacoes: 5);
        var transacao = Fabricas.Transacao();
        var perfil = Fabricas.PerfilNovo();

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.Null(resultado);
    }
}
