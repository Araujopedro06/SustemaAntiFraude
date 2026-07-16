using Antifraude.Domain.Entidades;

namespace Antifraude.Domain.Portas;

public interface IRepositorioPerfilRisco
{
    Task<PerfilRisco?> ObterPorClienteIdAsync(Guid clienteId, CancellationToken cancellationToken = default);

    Task SalvarAsync(PerfilRisco perfil, CancellationToken cancellationToken = default);
}
