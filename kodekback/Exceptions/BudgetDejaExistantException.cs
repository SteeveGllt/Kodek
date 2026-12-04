namespace kodekback.Exceptions;

public class BudgetDejaExistantException : Exception
{
    public BudgetDejaExistantException()
        : base("Le budget existe déjà") { }
}