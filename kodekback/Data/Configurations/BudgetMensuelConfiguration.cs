using kodekback.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace kodekback.Data.Configurations;

public class BudgetMensuelConfiguration : IEntityTypeConfiguration<BudgetMensuel>
{
    public void Configure(EntityTypeBuilder<BudgetMensuel> builder)
    {
        builder.HasIndex(b => new {b.UtilisateurId, b.Annee, b.Mois}).IsUnique();
    }
}