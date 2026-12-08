namespace kodekback.Domain.Entities;

public class Echeance
{
    public int Id { get; set; }
    public required string Nom { get; set; }
    public required decimal Montant { get; set; }
    public required int JourDuMois { get; set; }
    public bool Active { get; set; } = true;

    public int EnveloppeId { get; set; }
    public Enveloppe? Enveloppe { get; set; }

    public List<Depense> Depenses { get; set; } = [];
}