namespace kodekback.Domain.Exceptions;

public class CompteNonSupprimableException : Exception
{
    public CompteNonSupprimableException()
        : base("Ce compte a des virements ou des transferts : il ne peut pas être supprimé") { }
}