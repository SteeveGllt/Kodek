using kodekback.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace kodekback.Data.Configurations;

public class TransfertConfiguration : IEntityTypeConfiguration<Transfert>
{
    public void Configure(EntityTypeBuilder<Transfert> builder)
    {
        builder.HasOne(t => t.EnveloppeSource)
                .WithMany(e => e.TransfertsSortants)
                .HasForeignKey(t => t.EnveloppeSourceId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.EnveloppeDestination)
                .WithMany(e => e.TransfertsEntrants)
                .HasForeignKey(t => t.EnveloppeDestinationId)
                .OnDelete(DeleteBehavior.Restrict);
    }
}