namespace kodekback.Application.Dtos.Transferts;

public class TransfertReponseDto
{
    public required int Id { get; set; }
    public required decimal Montant { get; set; }
    public required DateTime Date { get; set; }
    public required int EnveloppeSourceId { get; set; }
    public required int EnveloppeDestinationId { get; set; }
}
