using System.ComponentModel.DataAnnotations;
using kodekback.Domain.Entities.Enums;

namespace kodekback.Application.Dtos.Enveloppes;

public class EnveloppeRequeteDto
{
    [MinLength(2)]
    [MaxLength(50)]
    public required string Nom { get; set; }

    [EnumDataType(typeof(TypeEnveloppe))]
    public required TypeEnveloppe TypeEnveloppe { get; set; }

    [Range(0, double.MaxValue)]
    public required decimal BudgetDefaut { get; set; }

    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public required string Couleur { get; set; }

    [MaxLength(50)]
    public required string Icone { get; set; }

    [Range(0, int.MaxValue)]
    public required int Ordre { get; set; }

    public required int CompteId { get; set; }
}