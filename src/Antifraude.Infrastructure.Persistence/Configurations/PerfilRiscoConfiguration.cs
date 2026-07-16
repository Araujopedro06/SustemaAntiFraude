using Antifraude.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Antifraude.Infrastructure.Persistence.Configurations;

public sealed class PerfilRiscoConfiguration : IEntityTypeConfiguration<PerfilRisco>
{
    public void Configure(EntityTypeBuilder<PerfilRisco> builder)
    {
        builder.ToTable("PerfisRisco");
        builder.HasKey(p => p.ClienteId);

        builder.Property(p => p.ValorMedioTransacoes).HasColumnType("decimal(18,2)");

        builder.PrimitiveCollection(p => p.DispositivosConhecidos).HasColumnName("DispositivosConhecidos");
        builder.PrimitiveCollection(p => p.PaisesUsuais).HasColumnName("PaisesUsuais");
        builder.PrimitiveCollection(p => p.HorariosUsuais).HasColumnName("HorariosUsuais");

        builder.OwnsOne(p => p.UltimaLocalizacao, localizacao =>
        {
            localizacao.Property(l => l.Latitude).HasColumnName("UltimaLatitude");
            localizacao.Property(l => l.Longitude).HasColumnName("UltimaLongitude");
            localizacao.Property(l => l.Pais).HasColumnName("UltimoPais").HasMaxLength(2);
        });

        builder.Ignore(p => p.EventosDeDominio);
    }
}
