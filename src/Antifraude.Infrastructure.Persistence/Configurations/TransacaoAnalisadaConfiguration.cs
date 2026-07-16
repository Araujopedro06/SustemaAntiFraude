using Antifraude.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Antifraude.Infrastructure.Persistence.Configurations;

public sealed class TransacaoAnalisadaConfiguration : IEntityTypeConfiguration<TransacaoAnalisada>
{
    public void Configure(EntityTypeBuilder<TransacaoAnalisada> builder)
    {
        builder.ToTable("Transacoes");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.ClienteId).IsRequired();
        builder.Property(t => t.Valor).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(t => t.Moeda).HasMaxLength(3).IsRequired();
        builder.Property(t => t.DataHora).IsRequired();
        builder.Property(t => t.Decisao).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.OwnsOne(t => t.Dispositivo, dispositivo =>
        {
            dispositivo.Property(d => d.Fingerprint).HasColumnName("DispositivoFingerprint").HasMaxLength(200).IsRequired();
            dispositivo.Property(d => d.Ip).HasColumnName("DispositivoIp").HasMaxLength(45).IsRequired();
            dispositivo.Property(d => d.UserAgent).HasColumnName("DispositivoUserAgent").HasMaxLength(500);
        });
        builder.Navigation(t => t.Dispositivo).IsRequired();

        builder.OwnsOne(t => t.Localizacao, localizacao =>
        {
            localizacao.Property(l => l.Latitude).HasColumnName("Latitude");
            localizacao.Property(l => l.Longitude).HasColumnName("Longitude");
            localizacao.Property(l => l.Pais).HasColumnName("Pais").HasMaxLength(2).IsRequired();
        });
        builder.Navigation(t => t.Localizacao).IsRequired();

        builder.OwnsOne(t => t.Score, score =>
        {
            score.Property(s => s.Valor).HasColumnName("Score");
        });

        builder.OwnsMany(t => t.RegrasDisparadas, regra =>
        {
            regra.ToTable("TransacaoRegrasDisparadas");
            regra.WithOwner().HasForeignKey("TransacaoId");
            regra.Property<int>("Id");
            regra.HasKey("Id");
            regra.Property(r => r.Tipo).HasConversion<string>().HasMaxLength(30).IsRequired();
            regra.Property(r => r.Nome).HasMaxLength(100).IsRequired();
            regra.Property(r => r.Peso).IsRequired();
            regra.Property(r => r.Descricao).HasMaxLength(500);
        });

        builder.Ignore(t => t.EventosDeDominio);
    }
}
