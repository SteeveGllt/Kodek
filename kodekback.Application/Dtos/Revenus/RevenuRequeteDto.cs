using System.ComponentModel.DataAnnotations;

namespace kodekback.Application.Dtos.Revenus;

public class RevenuRequeteDto
{
    [MinLength(2)]
    [MaxLength(50)]
    public required string Libelle { get; set; }

    [Range(0.01, double.MaxValue)]
    public required decimal Montant { get; set; }

    public required DateTime Date { get; set; }
    public required int CompteId { get; set; }
}