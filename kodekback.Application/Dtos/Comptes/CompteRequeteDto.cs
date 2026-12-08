using System.ComponentModel.DataAnnotations;
using kodekback.Domain.Entities.Enums;

namespace kodekback.Application.Dtos.Comptes;

public class CompteRequeteDto
{
    [MinLength(2)]
    [MaxLength(50)]
    public required string Nom { get; set; }

    [EnumDataType(typeof(TypeCompte))]
    public required TypeCompte TypeCompte { get; set; }

    public required decimal SoldeInitial { get; set; }

    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public required string Couleur { get; set; }
}