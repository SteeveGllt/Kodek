using kodekback.Domain.Calculs;
using kodekback.Application.Abstractions;
using kodekback.Application.Dtos.Budgets;
using kodekback.Domain.Entities;
using kodekback.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Application.Services;

public class BudgetService : IBudgetService
{
    private readonly IAppDbContext _context;

    public BudgetService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<BudgetReponseDto> ObtenirParMoisAsync(int annee, int mois, int utilisateurId)
    {
        var budget = await _context.BudgetsMensuels
            .Include(b => b.Allocations)
                .ThenInclude(a => a.Enveloppe)
            .FirstOrDefaultAsync(b => b.Annee == annee && b.Mois == mois && b.UtilisateurId == utilisateurId);

        if (budget is null)
        {
            throw new BudgetIntrouvableException();
        }

        return await VersDtoAsync(budget);
    }

    public async Task<BudgetReponseDto> CreerAsync(BudgetCreationDto dto, int utilisateurId)
    {
        if (await _context.BudgetsMensuels.AnyAsync(b => b.Mois == dto.Mois && b.Annee == dto.Annee && b.UtilisateurId == utilisateurId))
        {
            throw new BudgetDejaExistantException();
        }

        var enveloppes = await _context.Enveloppes
            .Where(e => e.Compte!.UtilisateurId == utilisateurId && !e.Archivee)
            .ToListAsync();

        var budget = new BudgetMensuel
        {
            Mois = dto.Mois,
            Annee = dto.Annee,
            RevenuPrevu = dto.RevenuPrevu,
            UtilisateurId = utilisateurId
        };

        foreach (var enveloppe in enveloppes)
        {
            budget.Allocations.Add(new Allocation
            {
                Enveloppe = enveloppe,
                Montant = enveloppe.BudgetDefaut
            });
        }

        _context.BudgetsMensuels.Add(budget);
        await _context.SaveChangesAsync();

        return await VersDtoAsync(budget);
    }

    public async Task<BudgetReponseDto> ModifierAsync(int budgetId, BudgetModificationDto dto, int utilisateurId)
    {
        var budget = await TrouverBudgetAsync(budgetId, utilisateurId);

        budget.RevenuPrevu = dto.RevenuPrevu;
        await _context.SaveChangesAsync();

        return await VersDtoAsync(budget);
    }

    public async Task<BudgetReponseDto> DefinirAllocationAsync(int budgetId, int enveloppeId, AllocationRequeteDto dto, int utilisateurId)
    {
        var budget = await TrouverBudgetAsync(budgetId, utilisateurId);
        var enveloppe = await TrouverEnveloppeAsync(enveloppeId, utilisateurId);

        var allocation = budget.Allocations.FirstOrDefault(a => a.EnveloppeId == enveloppeId);

        if (allocation is null)
        {
            budget.Allocations.Add(new Allocation
            {
                Enveloppe = enveloppe,
                Montant = dto.Montant
            });
        }
        else
        {
            allocation.Montant = dto.Montant;
        }

        await _context.SaveChangesAsync();

        return await VersDtoAsync(budget);
    }

    private async Task<Enveloppe> TrouverEnveloppeAsync(int enveloppeId, int utilisateurId)
    {
        var enveloppe = await _context.Enveloppes
            .FirstOrDefaultAsync(e => e.Id == enveloppeId && e.Compte!.UtilisateurId == utilisateurId);

        if (enveloppe is null)
        {
            throw new EnveloppeIntrouvableException();
        }

        return enveloppe;
    }

    private static BudgetReponseDto VersDto(BudgetMensuel budgetMensuel, Dictionary<int, List<MouvementMensuel>> mouvements)
    {
        var totalAlloue = budgetMensuel.Allocations.Sum(a => a.Montant);
        var resteAAllouer = budgetMensuel.RevenuPrevu - totalAlloue;

        var allocations = budgetMensuel.Allocations
            .OrderBy(a => a.Enveloppe!.Ordre)
            .Select(a =>
            {
                var mouvementsEnveloppe = mouvements[a.EnveloppeId];

                return new AllocationReponseDto
                {
                    EnveloppeId = a.EnveloppeId,
                    NomEnveloppe = a.Enveloppe!.Nom,
                    CouleurEnveloppe = a.Enveloppe.Couleur,
                    IconeEnveloppe = a.Enveloppe.Icone,
                    Montant = a.Montant,
                    Depense = mouvementsEnveloppe
                        .Where(m => m.Annee == budgetMensuel.Annee && m.Mois == budgetMensuel.Mois)
                        .Sum(m => m.Depenses),
                    Reste = CalculReste.Calculer(a.Enveloppe.TypeEnveloppe, mouvementsEnveloppe, budgetMensuel.Annee, budgetMensuel.Mois)
                };
            })
            .ToList();

        return new BudgetReponseDto
        {
            Id = budgetMensuel.Id,
            Annee = budgetMensuel.Annee,
            Mois = budgetMensuel.Mois,
            RevenuPrevu = budgetMensuel.RevenuPrevu,
            TotalAlloue = totalAlloue,
            ResteAAllouer = resteAAllouer,
            Allocations = allocations
        };
    }

    private async Task<BudgetReponseDto> VersDtoAsync(BudgetMensuel budget)
    {
        var enveloppeIds = budget.Allocations.Select(a => a.EnveloppeId).ToList();
        var mouvements = await ChargerMouvementsAsync(enveloppeIds, budget.Annee, budget.Mois);

        return VersDto(budget, mouvements);
    }

    private async Task<BudgetMensuel> TrouverBudgetAsync(int budgetId, int utilisateurId)
    {
        var budget = await _context.BudgetsMensuels
            .Include(b => b.Allocations)
                .ThenInclude(a => a.Enveloppe)
            .FirstOrDefaultAsync(b => b.Id == budgetId && b.UtilisateurId == utilisateurId);

        if (budget is null)
        {
            throw new BudgetIntrouvableException();
        }

        return budget;
    }

    private async Task<Dictionary<int, List<MouvementMensuel>>> ChargerMouvementsAsync(List<int> enveloppeIds, int annee, int mois)
    {
        var debutMoisSuivant = new DateTime(annee, mois, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(1);
        var mouvements = enveloppeIds.ToDictionary(id => id, id => new List<MouvementMensuel>());

        // 1. Allocations des budgets jusqu'au mois demandé
        var allocations = await _context.Allocations
            .Include(a => a.BudgetMensuel)
            .AsNoTracking()
            .Where(a => enveloppeIds.Contains(a.EnveloppeId)
                && (a.BudgetMensuel!.Annee < annee
                    || (a.BudgetMensuel.Annee == annee && a.BudgetMensuel.Mois <= mois)))
            .ToListAsync();

        foreach (var a in allocations)
        {
            mouvements[a.EnveloppeId].Add(new MouvementMensuel(a.BudgetMensuel!.Annee, a.BudgetMensuel.Mois, a.Montant, 0m, 0m, 0m));
        }

        // 2. Dépenses jusqu'à la fin du mois demandé
        var depenses = await _context.Depenses
            .AsNoTracking()
            .Where(d => enveloppeIds.Contains(d.EnveloppeId) && d.Date < debutMoisSuivant)
            .ToListAsync();

        foreach (var d in depenses)
        {
            mouvements[d.EnveloppeId].Add(new MouvementMensuel(d.Date.Year, d.Date.Month, 0m, 0m, 0m, d.Montant));
        }

        // 3. Transferts : une seule requête, deux mouvements par transfert
        var transferts = await _context.Transferts
            .AsNoTracking()
            .Where(t => (enveloppeIds.Contains(t.EnveloppeSourceId) || enveloppeIds.Contains(t.EnveloppeDestinationId))
                && t.Date < debutMoisSuivant)
            .ToListAsync();

        foreach (var t in transferts)
        {
            if (mouvements.TryGetValue(t.EnveloppeDestinationId, out var entrants))
            {
             entrants.Add(new MouvementMensuel(t.Date.Year, t.Date.Month, 0m, t.Montant, 0m, 0m));
            }

            if (mouvements.TryGetValue(t.EnveloppeSourceId, out var sortants))
            {
                sortants.Add(new MouvementMensuel(t.Date.Year, t.Date.Month, 0m, 0m, t.Montant, 0m));
            }
        }

        return mouvements;
    }
}