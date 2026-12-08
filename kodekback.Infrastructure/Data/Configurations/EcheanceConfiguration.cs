using kodekback.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace kodekback.Infrastructure.Data.Configurations;

public class EcheanceConfiguration : IEntityTypeConfiguration<Echeance>
{
    public void Configure(EntityTypeBuilder<Echeance> builder)
    {
        builder.ToTable(t =>
         {
             t.HasCheckConstraint("CK_Echeance_JourDuMois", "\"JourDuMois\" BETWEEN 1 AND 31");
             t.HasCheckConstraint("CK_Echeance_Montant", "\"Montant\" > 0");
         });
        builder.Property(e => e.Nom).HasMaxLength(50);
    }
}