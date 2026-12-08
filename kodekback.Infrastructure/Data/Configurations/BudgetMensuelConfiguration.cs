using kodekback.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace kodekback.Infrastructure.Data.Configurations;

public class BudgetMensuelConfiguration : IEntityTypeConfiguration<BudgetMensuel>
{
    public void Configure(EntityTypeBuilder<BudgetMensuel> builder)
    {
        builder.HasIndex(b => new { b.UtilisateurId, b.Annee, b.Mois }).IsUnique();
        builder.ToTable(t => t.HasCheckConstraint("CK_BudgetMensuel_Mois", "\"Mois\" BETWEEN 1 AND 12"));
    }
}