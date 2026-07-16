using Antifraude.Application.Dtos;
using Antifraude.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace Antifraude.Api.Controllers;

[ApiController]
[Route("api/transacoes")]
public sealed class TransacoesController : ControllerBase
{
    private readonly AnalisarTransacaoUseCase _analisarTransacaoUseCase;
    private readonly ConsultarHistoricoTransacaoUseCase _consultarHistoricoTransacaoUseCase;

    public TransacoesController(
        AnalisarTransacaoUseCase analisarTransacaoUseCase,
        ConsultarHistoricoTransacaoUseCase consultarHistoricoTransacaoUseCase)
    {
        _analisarTransacaoUseCase = analisarTransacaoUseCase;
        _consultarHistoricoTransacaoUseCase = consultarHistoricoTransacaoUseCase;
    }

    [HttpPost("analisar")]
    [ProducesResponseType(typeof(AnalisarTransacaoResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<AnalisarTransacaoResponse>> Analisar(
        [FromBody] AnalisarTransacaoRequest request,
        CancellationToken cancellationToken)
    {
        var resposta = await _analisarTransacaoUseCase.ExecutarAsync(request, cancellationToken);
        return Ok(resposta);
    }

    [HttpGet("historico/{clienteId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyCollection<TransacaoResumoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<TransacaoResumoDto>>> Historico(
        Guid clienteId,
        [FromQuery] int quantidade,
        CancellationToken cancellationToken)
    {
        var historico = await _consultarHistoricoTransacaoUseCase.ExecutarAsync(
            clienteId, quantidade <= 0 ? 50 : quantidade, cancellationToken);
        return Ok(historico);
    }
}
