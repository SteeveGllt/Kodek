namespace kodekback.Application.Dtos.Virements;

public class VirementReponseDto
{
    public required int Id { get; set; }
    public required decimal Montant { get; set; }
    public required DateTime Date { get; set; }
    public required int CompteSourceId { get; set; }
    public required int CompteDestinationId { get; set; }
}
