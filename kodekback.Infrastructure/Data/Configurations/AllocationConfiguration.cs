using kodekback.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace kodekback.Infrastructure.Data.Configurations;

public class AllocationConfiguration : IEntityTypeConfiguration<Allocation>
{
    public void Configure(EntityTypeBuilder<Allocation> builder)
    {
        builder.HasIndex(a => new { a.BudgetMensuelId, a.EnveloppeId }).IsUnique();
        builder.ToTable(a => a.HasCheckConstraint("CK_Allocation_Montant", "\"Montant\" >= 0"));
    }
}