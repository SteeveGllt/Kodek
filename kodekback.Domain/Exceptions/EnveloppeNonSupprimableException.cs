namespace kodekback.Domain.Exceptions;

public class EnveloppeNonSupprimableException : Exception
{
    public EnveloppeNonSupprimableException()
        : base("Cette enveloppe a des transferts : elle ne peut pas être supprimée") { }
}