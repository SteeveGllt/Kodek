using kodekback.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace kodekback.Data.Configurations;

public class DepenseConfiguration : IEntityTypeConfiguration<Depense>
{
    public void Configure(EntityTypeBuilder<Depense> builder)
    {
        builder.ToTable(d => d.HasCheckConstraint("CK_Depense_Montant", "\"Montant\" > 0"));
    }
}