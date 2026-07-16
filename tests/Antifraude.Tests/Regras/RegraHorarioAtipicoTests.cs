using Antifraude.Domain.Regras;
using Xunit;

namespace Antifraude.Tests.Regras;

public class RegraHorarioAtipicoTests
{
    private static readonly int[] HorariosUsuais = [9, 10, 11, 12, 13];

    [Fact]
    public async Task Dispara_QuandoHorarioForaDoPadrao()
    {
        var regra = new RegraHorarioAtipico();
        var perfil = Fabricas.PerfilComHistorico(horariosUsuais: HorariosUsuais);
        var transacao = Fabricas.Transacao(dataHora: new DateTime(2026, 7, 6, 3, 0, 0, DateTimeKind.Utc));

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.NotNull(resultado);
    }

    [Fact]
    public async Task NaoDispara_QuandoHorarioDentroDoPadrao()
    {
        var regra = new RegraHorarioAtipico();
        var perfil = Fabricas.PerfilComHistorico(horariosUsuais: HorariosUsuais);
        var transacao = Fabricas.Transacao(dataHora: new DateTime(2026, 7, 6, 10, 0, 0, DateTimeKind.Utc));

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task NaoDispara_QuandoAindaNaoHaDadosSuficientes()
    {
        var regra = new RegraHorarioAtipico();
        var perfil = Fabricas.PerfilComHistorico(horariosUsuais: [9, 10]);
        var transacao = Fabricas.Transacao(dataHora: new DateTime(2026, 7, 6, 3, 0, 0, DateTimeKind.Utc));

        var resultado = await regra.AvaliarAsync(transacao, perfil);

        Assert.Null(resultado);
    }
}
