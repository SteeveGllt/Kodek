using kodekback.Domain.Entities.Enums;

namespace kodekback.Application.Dtos.Comptes;

public class CompteReponseDto
{
    public required int Id { get; set; }
    public required string Nom { get; set; }
    public required TypeCompte TypeCompte { get; set; }
    public required decimal SoldeInitial { get; set; }
    public required string Couleur { get; set; }
    public required decimal Solde { get; set; }
}