namespace kodekback.Domain.Entities;

public class Allocation
{
    public int Id { get; set; }
    public required decimal Montant { get; set; }

    public int BudgetMensuelId { get; set; }
    public BudgetMensuel? BudgetMensuel { get; set; }
    public int EnveloppeId { get; set; }
    public Enveloppe? Enveloppe { get; set; }

}