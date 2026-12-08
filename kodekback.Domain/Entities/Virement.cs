namespace kodekback.Domain.Entities;

public class Virement
{
    public int Id { get; set; }
    public required decimal Montant { get; set; }
    public required DateTime Date { get; set; }

    public int CompteSourceId { get; set; }
    public Compte? CompteSource { get; set; }
    public int CompteDestinationId { get; set; }
    public Compte? CompteDestination { get; set; }
}