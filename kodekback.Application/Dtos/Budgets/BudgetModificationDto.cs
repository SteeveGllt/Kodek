using System.ComponentModel.DataAnnotations;

namespace kodekback.Application.Dtos.Budgets;

public class BudgetModificationDto
{
    [Range(0, double.MaxValue)]
    public required decimal RevenuPrevu { get; set; }
}