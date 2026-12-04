using System.ComponentModel.DataAnnotations;
namespace kodekback.Dtos.Budgets;

public class AllocationRequeteDto
{
    [Range(0, double.MaxValue)]
    public required decimal Montant { get; set; }
}