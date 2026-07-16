using Antifraude.Application.Dtos;
using Antifraude.Application.Portas;
using Antifraude.Application.UseCases;
using Antifraude.Domain.Entidades;
using Antifraude.Domain.Enums;
using Antifraude.Domain.Portas;
using Antifraude.Domain.Regras;
using Antifraude.Domain.ValueObjects;
using Moq;
using Xunit;

namespace Antifraude.Tests.UseCases;

public class AnalisarTransacaoUseCaseTests
{
    private readonly Mock<IRepositorioPerfilRisco> _repositorioPerfilRisco = new();
    private readonly Mock<IRepositorioTransacao> _repositorioTransacao = new();
    private readonly Mock<IMotorDeRegras> _motorDeRegras = new();
    private readonly Mock<IServicoGeolocalizacao> _servicoGeolocalizacao = new();
    private readonly Mock<IProvedorScoreExterno> _provedorScoreExterno = new();
    private readonly Mock<INotificadorFraude> _notificadorFraude = new();

    private AnalisarTransacaoUseCase CriarUseCase() => new(
        _repositorioPerfilRisco.Object,
        _repositorioTransacao.Object,
        _motorDeRegras.Object,
        _servicoGeolocalizacao.Object,
        _provedorScoreExterno.Object,
        _notificadorFraude.Object);

    private AnalisarTransacaoRequest CriarRequest(Guid clienteId) => new(
        clienteId,
        Valor: 150m,
        Moeda: "BRL",
        DispositivoFingerprint: "fp-1",
        DispositivoIp: "203.0.113.10",
        DispositivoUserAgent: "UA/1.0",
        DataHora: new DateTime(2026, 7, 6, 10, 0, 0, DateTimeKind.Utc));

    private void ConfigurarDependenciasPadrao(Guid clienteId, ResultadoAnaliseRisco resultado)
    {
        _repositorioPerfilRisco
            .Setup(r => r.ObterPorClienteIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PerfilRisco?)null);

        _servicoGeolocalizacao
            .Setup(s => s.ResolverLocalizacaoAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Fabricas.SaoPaulo);

        _motorDeRegras
            .Setup(m => m.ExecutarAsync(It.IsAny<TransacaoAnalisada>(), It.IsAny<PerfilRisco>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(resultado);

        _provedorScoreExterno
            .Setup(p => p.ObterScoreComplementarAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((int?)null);
    }

    [Fact]
    public async Task CriaPerfilNovo_QuandoClienteNaoTemPerfilExistente()
    {
        var clienteId = Guid.NewGuid();
        var resultado = new ResultadoAnaliseRisco(ScoreRisco.Criar(10), [], Decisao.Aprovada);
        ConfigurarDependenciasPadrao(clienteId, resultado);

        var useCase = CriarUseCase();
        var resposta = await useCase.ExecutarAsync(CriarRequest(clienteId));

        Assert.Equal("Aprovada", resposta.Decisao);
        _repositorioTransacao.Verify(r => r.AdicionarAsync(It.IsAny<TransacaoAnalisada>(), It.IsAny<CancellationToken>()), Times.Once);
        _repositorioPerfilRisco.Verify(r => r.SalvarAsync(It.IsAny<PerfilRisco>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Notifica_QuandoDecisaoENegada()
    {
        var clienteId = Guid.NewGuid();
        var resultado = new ResultadoAnaliseRisco(ScoreRisco.Criar(90), [], Decisao.Negada);
        ConfigurarDependenciasPadrao(clienteId, resultado);

        var useCase = CriarUseCase();
        await useCase.ExecutarAsync(CriarRequest(clienteId));

        _notificadorFraude.Verify(n => n.NotificarAsync(It.IsAny<Domain.Eventos.TransacaoSinalizadaComoSuspeitaEvent>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task NaoNotifica_QuandoDecisaoEAprovada()
    {
        var clienteId = Guid.NewGuid();
        var resultado = new ResultadoAnaliseRisco(ScoreRisco.Criar(10), [], Decisao.Aprovada);
        ConfigurarDependenciasPadrao(clienteId, resultado);

        var useCase = CriarUseCase();
        await useCase.ExecutarAsync(CriarRequest(clienteId));

        _notificadorFraude.Verify(n => n.NotificarAsync(It.IsAny<Domain.Eventos.TransacaoSinalizadaComoSuspeitaEvent>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RespostaContemScoreERegrasDisparadasDoResultado()
    {
        var clienteId = Guid.NewGuid();
        var regraDisparada = new RegraDisparada(TipoRegra.NovoDispositivo, "Novo Dispositivo", 20, "fingerprint desconhecido");
        var resultado = new ResultadoAnaliseRisco(ScoreRisco.Criar(20), [regraDisparada], Decisao.Aprovada);
        ConfigurarDependenciasPadrao(clienteId, resultado);

        var useCase = CriarUseCase();
        var resposta = await useCase.ExecutarAsync(CriarRequest(clienteId));

        Assert.Equal(20, resposta.Score);
        Assert.Single(resposta.RegrasDisparadas);
        Assert.Equal("Novo Dispositivo", resposta.RegrasDisparadas.First().Nome);
    }
}
