using Antifraude.Application.Dtos;
using Antifraude.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace Antifraude.Api.Controllers;

[ApiController]
[Route("api/perfis-risco")]
public sealed class PerfisRiscoController : ControllerBase
{
    private readonly AtualizarPerfilRiscoUseCase _atualizarPerfilRiscoUseCase;

    public PerfisRiscoController(AtualizarPerfilRiscoUseCase atualizarPerfilRiscoUseCase) =>
        _atualizarPerfilRiscoUseCase = atualizarPerfilRiscoUseCase;

    [HttpPost("{clienteId:guid}/reconstruir")]
    [ProducesResponseType(typeof(PerfilRiscoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PerfilRiscoDto>> Reconstruir(Guid clienteId, CancellationToken cancellationToken)
    {
        var perfil = await _atualizarPerfilRiscoUseCase.ExecutarAsync(clienteId, cancellationToken);
        return Ok(perfil);
    }
}
