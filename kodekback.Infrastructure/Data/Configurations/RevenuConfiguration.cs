using kodekback.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace kodekback.Infrastructure.Data.Configurations;

public class RevenuConfiguration : IEntityTypeConfiguration<Revenu>
{
    public void Configure(EntityTypeBuilder<Revenu> builder)
    {
        builder.ToTable(r => r.HasCheckConstraint("CK_Revenu_Montant", "\"Montant\" > 0"));
        builder.Property(r => r.Libelle).HasMaxLength(50);
    }
}