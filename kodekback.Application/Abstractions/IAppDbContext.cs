using kodekback.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Allocation> Allocations { get; }
    DbSet<BudgetMensuel> BudgetsMensuels { get; }
    DbSet<Compte> Comptes { get; }
    DbSet<Depense> Depenses { get; }
    DbSet<Echeance> Echeances { get; }
    DbSet<Enveloppe> Enveloppes { get; }
    DbSet<Revenu> Revenus { get; }
    DbSet<Transfert> Transferts { get; }
    DbSet<Utilisateur> Utilisateurs { get; }
    DbSet<Virement> Virements { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
