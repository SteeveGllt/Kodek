namespace kodekback.Domain.Entities;

public class Revenu
{
    public int Id { get; set; }
    public required string Libelle { get; set; }
    public required decimal Montant { get; set; }
    public required DateTime Date { get; set; }

    public int CompteId { get; set; }
    public Compte? Compte { get; set; }
}
