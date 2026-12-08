using kodekback.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace kodekback.Infrastructure.Data.Configurations;

public class EnveloppeConfiguration : IEntityTypeConfiguration<Enveloppe>
{
    public void Configure(EntityTypeBuilder<Enveloppe> builder)
    {
        builder.Property(c => c.Nom).HasMaxLength(50);
        builder.Property(c => c.Icone).HasMaxLength(50);
    }
}