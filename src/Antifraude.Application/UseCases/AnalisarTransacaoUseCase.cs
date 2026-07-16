using Antifraude.Application.Dtos;
using Antifraude.Application.Portas;
using Antifraude.Domain.Entidades;
using Antifraude.Domain.Eventos;
using Antifraude.Domain.Portas;
using Antifraude.Domain.ValueObjects;

namespace Antifraude.Application.UseCases;

/// <summary>Orquestra: busca perfil de risco -> roda motor de regras -> calcula score -> decide -> persiste -> publica eventos.</summary>
public sealed class AnalisarTransacaoUseCase
{
    private readonly IRepositorioPerfilRisco _repositorioPerfilRisco;
    private readonly IRepositorioTransacao _repositorioTransacao;
    private readonly IMotorDeRegras _motorDeRegras;
    private readonly IServicoGeolocalizacao _servicoGeolocalizacao;
    private readonly IProvedorScoreExterno _provedorScoreExterno;
    private readonly INotificadorFraude _notificadorFraude;

    public AnalisarTransacaoUseCase(
        IRepositorioPerfilRisco repositorioPerfilRisco,
        IRepositorioTransacao repositorioTransacao,
        IMotorDeRegras motorDeRegras,
        IServicoGeolocalizacao servicoGeolocalizacao,
        IProvedorScoreExterno provedorScoreExterno,
        INotificadorFraude notificadorFraude)
    {
        _repositorioPerfilRisco = repositorioPerfilRisco;
        _repositorioTransacao = repositorioTransacao;
        _motorDeRegras = motorDeRegras;
        _servicoGeolocalizacao = servicoGeolocalizacao;
        _provedorScoreExterno = provedorScoreExterno;
        _notificadorFraude = notificadorFraude;
    }

    public async Task<AnalisarTransacaoResponse> ExecutarAsync(
        AnalisarTransacaoRequest request,
        CancellationToken cancellationToken = default)
    {
        var dispositivo = new Dispositivo(
            request.DispositivoFingerprint,
            request.DispositivoIp,
            request.DispositivoUserAgent ?? string.Empty);

        var localizacao = await _servicoGeolocalizacao.ResolverLocalizacaoAsync(request.DispositivoIp, cancellationToken);
        var dataHora = request.DataHora ?? DateTime.UtcNow;

        var transacao = TransacaoAnalisada.Criar(
            request.ClienteId, request.Valor, request.Moeda, dispositivo, localizacao, dataHora);

        var perfil = await _repositorioPerfilRisco.ObterPorClienteIdAsync(request.ClienteId, cancellationToken)
                      ?? PerfilRisco.NovoPerfil(request.ClienteId);

        var resultado = await _motorDeRegras.ExecutarAsync(transacao, perfil, cancellationToken);
        transacao.AplicarResultadoAnalise(resultado);

        var scoreExterno = await _provedorScoreExterno.ObterScoreComplementarAsync(request.ClienteId, cancellationToken);

        perfil.RegistrarTransacao(transacao);

        await _repositorioTransacao.AdicionarAsync(transacao, cancellationToken);
        await _repositorioPerfilRisco.SalvarAsync(perfil, cancellationToken);

        foreach (var evento in transacao.EventosDeDominio.OfType<TransacaoSinalizadaComoSuspeitaEvent>())
        {
            await _notificadorFraude.NotificarAsync(evento, cancellationToken);
        }

        transacao.LimparEventos();

        return new AnalisarTransacaoResponse(
            transacao.Id,
            transacao.Decisao.ToString(),
            transacao.Score!.Valor,
            scoreExterno,
            transacao.RegrasDisparadas.Select(r => new RegraDisparadaDto(r.Nome, r.Peso, r.Descricao)).ToList());
    }
}
