namespace kodekback.Domain.Entities;

public class Depense
{
    public int Id { get; set; }
    public required decimal Montant { get; set; }
    public required DateTime Date { get; set; }
    public string Note { get; set; } = string.Empty;

    public int EnveloppeId { get; set; }
    public Enveloppe? Enveloppe { get; set; }

    public int? EcheanceId { get; set; }
    public Echeance? Echeance { get; set; }
}