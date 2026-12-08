namespace kodekback.Application.Dtos.Echeances;

public class EcheanceReponseDto
{
    public required int Id { get; set; }
    public required string Nom { get; set; }
    public required decimal Montant { get; set; }
    public required int JourDuMois { get; set; }
    public required bool Active { get; set; }
    public required int EnveloppeId { get; set; }
}
