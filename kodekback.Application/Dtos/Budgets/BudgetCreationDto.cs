using System.ComponentModel.DataAnnotations;

namespace kodekback.Application.Dtos.Budgets;

public class BudgetCreationDto
{
    [Range(1, 12)]
    public required int Mois { get; set; }

    [Range(2026, 2200)]
    public required int Annee { get; set; }

    [Range(0, double.MaxValue)]
    public required decimal RevenuPrevu { get; set; }
}