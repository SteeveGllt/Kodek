using kodekback.Application.Abstractions;
using kodekback.Domain.Entities;
using kodekback.Domain.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Allocation> Allocations => Set<Allocation>();
    public DbSet<BudgetMensuel> BudgetsMensuels => Set<BudgetMensuel>();
    public DbSet<Compte> Comptes => Set<Compte>();
    public DbSet<Depense> Depenses => Set<Depense>();
    public DbSet<Echeance> Echeances => Set<Echeance>();
    public DbSet<Enveloppe> Enveloppes => Set<Enveloppe>();
    public DbSet<Revenu> Revenus => Set<Revenu>();
    public DbSet<Transfert> Transferts => Set<Transfert>();
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Virement> Virements => Set<Virement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<TypeCompte>().HaveConversion<string>();
        configurationBuilder.Properties<TypeEnveloppe>().HaveConversion<string>();
        configurationBuilder.Properties<ModeTheme>().HaveConversion<string>();

        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
    }
}