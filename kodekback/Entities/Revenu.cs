namespace kodekback.Entities;

public class Revenu
{
    public int Id { get; set; }
    public required string Libelle { get; set; }
    public required decimal Montant { get; set; }
    public DateTime Date { get; set; }

    public int CompteId { get; set; }
    public Compte? Compte { get; set; }
}
