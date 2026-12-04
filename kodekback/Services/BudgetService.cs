using System.ComponentModel.DataAnnotations;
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

    private async Task VerifierEnveloppeAsync(int enveloppeId, int utilisateurId)
    {
        if (!await _context.Enveloppes.AnyAsync(e => e.Id == enveloppeId && e.Compte!.UtilisateurId == utilisateurId))
        {
            throw new EnveloppeIntrouvableException();
        }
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