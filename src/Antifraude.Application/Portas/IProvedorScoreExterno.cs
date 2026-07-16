namespace Antifraude.Application.Portas;

/// <summary>Porta de saída: score complementar de um bureau/provedor externo de risco (informativo, não decide sozinho).</summary>
public interface IProvedorScoreExterno
{
    Task<int?> ObterScoreComplementarAsync(Guid clienteId, CancellationToken cancellationToken = default);
}
