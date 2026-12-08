using System.ComponentModel.DataAnnotations;
namespace kodekback.Application.Dtos.Budgets;

public class AllocationRequeteDto
{
    [Range(0, double.MaxValue)]
    public required decimal Montant { get; set; }
}