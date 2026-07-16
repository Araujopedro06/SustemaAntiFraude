using Antifraude.Domain.Entidades;
using Antifraude.Domain.Portas;
using Microsoft.EntityFrameworkCore;

namespace Antifraude.Infrastructure.Persistence.Repositorios;

public sealed class RepositorioTransacao : IRepositorioTransacao
{
    private readonly AntifraudeDbContext _contexto;

    public RepositorioTransacao(AntifraudeDbContext contexto) => _contexto = contexto;

    public async Task AdicionarAsync(TransacaoAnalisada transacao, CancellationToken cancellationToken = default)
    {
        await _contexto.Transacoes.AddAsync(transacao, cancellationToken);
        await _contexto.SaveChangesAsync(cancellationToken);
    }

    public Task<TransacaoAnalisada?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _contexto.Transacoes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<IReadOnlyCollection<TransacaoAnalisada>> ObterHistoricoPorClienteAsync(
        Guid clienteId,
        int quantidade = 50,
        CancellationToken cancellationToken = default) =>
        await _contexto.Transacoes
            .AsNoTracking()
            .Where(t => t.ClienteId == clienteId)
            .OrderByDescending(t => t.DataHora)
            .Take(quantidade)
            .ToListAsync(cancellationToken);
}
