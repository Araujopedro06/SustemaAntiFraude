using Antifraude.Domain.Enums;

namespace Antifraude.Domain.ValueObjects;

public sealed record RegraDisparada
{
    public TipoRegra Tipo { get; }
    public string Nome { get; }
    public int Peso { get; }
    public string Descricao { get; }

    public RegraDisparada(TipoRegra tipo, string nome, int peso, string descricao)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome da regra é obrigatório.", nameof(nome));
        if (peso <= 0)
            throw new ArgumentOutOfRangeException(nameof(peso), peso, "Peso da regra deve ser positivo.");

        Tipo = tipo;
        Nome = nome;
        Peso = peso;
        Descricao = descricao ?? string.Empty;
    }
}
