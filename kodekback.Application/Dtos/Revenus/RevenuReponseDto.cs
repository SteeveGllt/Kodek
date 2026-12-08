namespace kodekback.Application.Dtos.Revenus;

public class RevenuReponseDto
{
    public required int Id { get; set; }
    public required string Libelle { get; set; }
    public required decimal Montant { get; set; }
    public required DateTime Date { get; set; }
    public required int CompteId { get; set; }
}