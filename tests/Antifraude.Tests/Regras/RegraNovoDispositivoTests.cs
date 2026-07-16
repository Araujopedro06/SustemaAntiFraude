using Antifraude.Domain.Regras;
using Xunit;

namespace Antifraude.Tests.Regras;

public class RegraNovoDispositivoTests
{
    [Fact]
    public async Task Dispara_QuandoFingerprintNuncaFoiVisto()
    {
        var regra = new RegraNovoDispositivo();
        var perfil = Fabricas.PerfilComHistorico(dispositivosConhecidos: ["fp-conhecido"]);
        var transacao = Fabricas.Transacao(dispositivo: Fabricas.Dispositivo("fp-desconhecido"));

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.NotNull(resultado);
    }

    [Fact]
    public async Task NaoDispara_QuandoFingerprintJaConhecido()
    {
        var regra = new RegraNovoDispositivo();
        var perfil = Fabricas.PerfilComHistorico(dispositivosConhecidos: ["fp-conhecido"]);
        var transacao = Fabricas.Transacao(dispositivo: Fabricas.Dispositivo("fp-conhecido"));

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.Null(resultado);
    }
}
