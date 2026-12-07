using kodekback.Data;
using kodekback.Dtos.Budgets;
using kodekback.Entities;
using kodekback.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Services;

public class BudgetService : IBudgetService
{
    private readonly AppDbContext _context;

    public BudgetService(AppDbContext context)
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

        return VersDto(budget);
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

        return VersDto(budget);
    }

    public async Task<BudgetReponseDto> ModifierAsync(int budgetId, BudgetModificationDto dto, int utilisateurId)
    {
        var budget = await TrouverBudgetAsync(budgetId, utilisateurId);

        budget.RevenuPrevu = dto.RevenuPrevu;
        await _context.SaveChangesAsync();

        return VersDto(budget);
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

        return VersDto(budget);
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

    private static BudgetReponseDto VersDto(BudgetMensuel budgetMensuel)
    {
        var totalAlloue = budgetMensuel.Allocations.Sum(a => a.Montant);
        var resteAAllouer = budgetMensuel.RevenuPrevu - totalAlloue;

        var allocations = budgetMensuel.Allocations
            .OrderBy(a => a.Enveloppe!.Ordre)
            .Select(a => new AllocationReponseDto
            {
                EnveloppeId = a.EnveloppeId,
                NomEnveloppe = a.Enveloppe!.Nom,
                CouleurEnveloppe = a.Enveloppe!.Couleur,
                IconeEnveloppe = a.Enveloppe!.Icone,
                Montant = a.Montant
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
}