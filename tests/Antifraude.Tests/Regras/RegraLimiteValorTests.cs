using Antifraude.Domain.Regras;
using Xunit;

namespace Antifraude.Tests.Regras;

public class RegraLimiteValorTests
{
    [Fact]
    public async Task Dispara_QuandoValorExcedeTresVezesAMedia()
    {
        var regra = new RegraLimiteValor();
        var perfil = Fabricas.PerfilComHistorico(valorMedioTransacoes: 100m);
        var transacao = Fabricas.Transacao(valor: 400m);

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.NotNull(resultado);
        Assert.Equal(regra.Peso, resultado!.Peso);
    }

    [Fact]
    public async Task NaoDispara_QuandoValorDentroDoLimite()
    {
        var regra = new RegraLimiteValor();
        var perfil = Fabricas.PerfilComHistorico(valorMedioTransacoes: 100m);
        var transacao = Fabricas.Transacao(valor: 250m);

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task NaoDispara_QuandoClienteNaoTemHistorico()
    {
        var regra = new RegraLimiteValor();
        var perfil = Fabricas.PerfilNovo();
        var transacao = Fabricas.Transacao(valor: 10_000m);

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.Null(resultado);
    }
}
