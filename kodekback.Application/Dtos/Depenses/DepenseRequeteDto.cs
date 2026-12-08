using System.ComponentModel.DataAnnotations;

namespace kodekback.Application.Dtos.Depenses;

public class DepenseRequeteDto
{
    [Range(0.01, double.MaxValue)]
    public required decimal Montant { get; set; }
    public required DateTime Date { get; set; }

    [MaxLength(100)]
    public string? Note { get; set; }
    
    public required int EnveloppeId { get; set; }
}