using kodekback.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace kodekback.Infrastructure.Data.Configurations;

public class DepenseConfiguration : IEntityTypeConfiguration<Depense>
{
    public void Configure(EntityTypeBuilder<Depense> builder)
    {
        builder.ToTable(d => d.HasCheckConstraint("CK_Depense_Montant", "\"Montant\" > 0"));
        builder.Property(d => d.Note).HasMaxLength(100);

        builder.HasOne(d => d.Echeance)
            .WithMany(e => e.Depenses)
            .HasForeignKey(d => d.EcheanceId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}