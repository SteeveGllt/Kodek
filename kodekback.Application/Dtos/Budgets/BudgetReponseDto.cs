namespace kodekback.Application.Dtos.Budgets;

public class BudgetReponseDto
{
    public required int Id { get; set; }
    public required int Annee { get; set; }
    public required int Mois { get; set; }
    public required decimal RevenuPrevu { get; set; }
    public required decimal TotalAlloue { get; set; }
    public required decimal ResteAAllouer { get; set; }
    public required List<AllocationReponseDto> Allocations { get; set; }
}