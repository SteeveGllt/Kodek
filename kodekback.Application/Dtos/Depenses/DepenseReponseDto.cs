namespace kodekback.Application.Dtos.Depenses;

public class DepenseReponseDto
{
    public required int Id { get; set; }
    public required decimal Montant { get; set; }
    public required DateTime Date { get; set; }
    public string Note { get; set; } = string.Empty;
    public required int EnveloppeId { get; set; }
}