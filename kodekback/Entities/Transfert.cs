namespace kodekback.Entities;

public class Transfert
{
    public int Id {get; set;}
    public required decimal Montant {get; set;}
    public DateTime Date {get; set;}

    public int EnveloppeSourceId { get; set; }
    public Enveloppe? EnveloppeSource { get; set; }
    public int EnveloppeDestinationId { get; set; }
    public Enveloppe? EnveloppeDestination { get; set; }
}