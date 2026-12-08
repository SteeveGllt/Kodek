using System.ComponentModel.DataAnnotations;

namespace kodekback.Application.Dtos.Transferts;

public class TransfertRequeteDto : IValidatableObject
{
    [Range(0.01, double.MaxValue)]
    public required decimal Montant { get; set; }

    public required DateTime Date { get; set; }

    public required int EnveloppeSourceId { get; set; }

    public required int EnveloppeDestinationId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EnveloppeSourceId == EnveloppeDestinationId)
        {
            yield return new ValidationResult(
                "L'enveloppe de destination doit être différente de l'enveloppe source.",
                [nameof(EnveloppeDestinationId)]);
        }
    }
}
