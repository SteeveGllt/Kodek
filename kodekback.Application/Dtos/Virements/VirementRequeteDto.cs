using System.ComponentModel.DataAnnotations;

namespace kodekback.Application.Dtos.Virements;

public class VirementRequeteDto : IValidatableObject
{
    [Range(0.01, double.MaxValue)]
    public required decimal Montant { get; set; }

    public required DateTime Date { get; set; }

    public required int CompteSourceId { get; set; }

    public required int CompteDestinationId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CompteSourceId == CompteDestinationId)
        {
            yield return new ValidationResult(
                "Le compte de destination doit être différent du compte source.",
                [nameof(CompteDestinationId)]);
        }
    }
}
