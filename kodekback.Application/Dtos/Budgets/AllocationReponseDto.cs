namespace kodekback.Application.Dtos.Budgets;

public class AllocationReponseDto
{
    public required int EnveloppeId { get; set; }
    public required string NomEnveloppe { get; set; }
    public required string CouleurEnveloppe { get; set; }
    public required string IconeEnveloppe { get; set; }
    public required decimal Montant { get; set; }
    public required decimal Depense { get; set; }
    public required decimal Reste { get; set; }
}