namespace kodekback.Domain.Entities;

public class BudgetMensuel
{
    public int Id { get; set; }
    public required int Mois { get; set; }
    public required int Annee { get; set; }
    public decimal RevenuPrevu { get; set; }
    public int UtilisateurId { get; set; }
    public Utilisateur? Utilisateur { get; set; }
    public List<Allocation> Allocations { get; set; } = [];
}