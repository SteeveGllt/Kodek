using System.ComponentModel.DataAnnotations;

namespace kodekback.Application.Dtos.Echeances;

public class EcheanceRequeteDto
{
    [MinLength(2)]
    [MaxLength(50)]
    public required string Nom { get; set; }

    [Range(0.01, double.MaxValue)]
    public required decimal Montant { get; set; }

    [Range(1, 31)]
    public required int JourDuMois { get; set; }

    public required bool Active { get; set; }

    public required int EnveloppeId { get; set; }
}
