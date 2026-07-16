using Antifraude.Domain.Regras;
using Xunit;

namespace Antifraude.Tests.Regras;

public class RegraMudancaGeograficaTests
{
    [Fact]
    public async Task Dispara_QuandoViagemImpossivel()
    {
        var regra = new RegraMudancaGeografica();
        var ultimaTransacaoEm = new DateTime(2026, 7, 6, 8, 0, 0, DateTimeKind.Utc);
        var perfil = Fabricas.PerfilComHistorico(
            ultimaLocalizacao: Fabricas.SaoPaulo,
            ultimaTransacaoEm: ultimaTransacaoEm);

        var transacao = Fabricas.Transacao(
            localizacao: Fabricas.Toquio,
            dataHora: ultimaTransacaoEm.AddHours(1));

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.NotNull(resultado);
    }

    [Fact]
    public async Task NaoDispara_QuandoNaoHaLocalizacaoAnterior()
    {
        var regra = new RegraMudancaGeografica();
        var perfil = Fabricas.PerfilNovo();
        var transacao = Fabricas.Transacao(localizacao: Fabricas.Toquio);

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task NaoDispara_QuandoViagemEPlausivel()
    {
        var regra = new RegraMudancaGeografica();
        var ultimaTransacaoEm = new DateTime(2026, 7, 6, 8, 0, 0, DateTimeKind.Utc);
        var perfil = Fabricas.PerfilComHistorico(
            ultimaLocalizacao: Fabricas.SaoPaulo,
            ultimaTransacaoEm: ultimaTransacaoEm);

        // Mesma cidade, poucos minutos depois: distância desprezível.
        var transacao = Fabricas.Transacao(
            localizacao: Fabricas.SaoPaulo,
            dataHora: ultimaTransacaoEm.AddMinutes(5));

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.Null(resultado);
    }
}
