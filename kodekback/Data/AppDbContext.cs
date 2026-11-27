using kodekback.Entities;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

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
}