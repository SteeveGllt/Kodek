using kodekback.Application.Dtos.Budgets;

namespace kodekback.Application.Services;

public interface IBudgetService
{
    Task<BudgetReponseDto> ObtenirParMoisAsync(int annee, int mois, int utilisateurId);
    Task<BudgetReponseDto> CreerAsync(BudgetCreationDto dto, int utilisateurId);
    Task<BudgetReponseDto> ModifierAsync(int budgetId, BudgetModificationDto dto, int utilisateurId);
    Task<BudgetReponseDto> DefinirAllocationAsync(int budgetId, int enveloppeId, AllocationRequeteDto dto, int utilisateurId);
}