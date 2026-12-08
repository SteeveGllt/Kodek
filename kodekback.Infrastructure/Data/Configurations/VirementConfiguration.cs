using kodekback.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace kodekback.Infrastructure.Data.Configurations;

public class VirementConfiguration : IEntityTypeConfiguration<Virement>
{
    public void Configure(EntityTypeBuilder<Virement> builder)
    {
        builder.HasOne(v => v.CompteSource)
                .WithMany(c => c.VirementsSortants)
                .HasForeignKey(v => v.CompteSourceId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.CompteDestination)
                .WithMany(c => c.VirementsEntrants)
                .HasForeignKey(v => v.CompteDestinationId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Virement_Montant", "\"Montant\" > 0");
                t.HasCheckConstraint("CK_Virement_Comptes", "\"CompteSourceId\" <> \"CompteDestinationId\"");
            });
    }
}