namespace Antifraude.Domain.Portas;

/// <summary>Checagem de janela deslizante: quantas transações um cliente fez no período informado.</summary>
public interface IVelocityChecker
{
    /// <summary>Registra a transação atual e retorna a contagem de transações do cliente dentro da janela.</summary>
    Task<int> RegistrarEContarAsync(Guid clienteId, TimeSpan janela, CancellationToken cancellationToken = default);
}
