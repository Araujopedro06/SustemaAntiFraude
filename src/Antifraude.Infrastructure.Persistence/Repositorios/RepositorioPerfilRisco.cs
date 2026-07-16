using Antifraude.Domain.Entidades;
using Antifraude.Domain.Portas;
using Microsoft.EntityFrameworkCore;

namespace Antifraude.Infrastructure.Persistence.Repositorios;

public sealed class RepositorioPerfilRisco : IRepositorioPerfilRisco
{
    private readonly AntifraudeDbContext _contexto;

    public RepositorioPerfilRisco(AntifraudeDbContext contexto) => _contexto = contexto;

    public Task<PerfilRisco?> ObterPorClienteIdAsync(Guid clienteId, CancellationToken cancellationToken = default) =>
        _contexto.PerfisRisco.FirstOrDefaultAsync(p => p.ClienteId == clienteId, cancellationToken);

    public async Task SalvarAsync(PerfilRisco perfil, CancellationToken cancellationToken = default)
    {
        var jaRastreado = _contexto.ChangeTracker.Entries<PerfilRisco>()
            .Any(e => e.Entity.ClienteId == perfil.ClienteId);

        if (!jaRastreado)
        {
            var existente = await _contexto.PerfisRisco.AnyAsync(p => p.ClienteId == perfil.ClienteId, cancellationToken);
            if (existente)
                _contexto.PerfisRisco.Update(perfil);
            else
                await _contexto.PerfisRisco.AddAsync(perfil, cancellationToken);
        }

        await _contexto.SaveChangesAsync(cancellationToken);
    }
}
