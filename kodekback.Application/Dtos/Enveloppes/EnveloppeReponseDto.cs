using kodekback.Domain.Entities.Enums;

namespace kodekback.Application.Dtos.Enveloppes;

public class EnveloppeReponseDto
{
    public required int Id { get; set; }
    public required string Nom { get; set; }
    public required TypeEnveloppe TypeEnveloppe { get; set; }
    public required decimal BudgetDefaut { get; set; }
    public required string Couleur { get; set; }
    public required string Icone { get; set; }
    public required int Ordre { get; set; }
    public required bool Archivee { get; set; }
    public required int CompteId { get; set; }
}