namespace kodekback.Domain.Exceptions;

public class BudgetIntrouvableException : Exception
{
    public BudgetIntrouvableException()
        : base("Le budget est introuvable") { }
}