using System.ComponentModel.DataAnnotations;

namespace kodekback.Dtos.Budgets;

public class BudgetModificationDto
{
    [Range(0, double.MaxValue)]
    public required decimal RevenuPrevu { get; set; }
}