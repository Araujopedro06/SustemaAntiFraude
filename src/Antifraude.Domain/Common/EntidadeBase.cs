namespace Antifraude.Domain.Common;

public abstract class EntidadeBase
{
    private readonly List<IDomainEvent> _eventosDeDominio = new();

    public IReadOnlyCollection<IDomainEvent> EventosDeDominio => _eventosDeDominio.AsReadOnly();

    protected void AdicionarEvento(IDomainEvent evento) => _eventosDeDominio.Add(evento);

    public void LimparEventos() => _eventosDeDominio.Clear();
}
