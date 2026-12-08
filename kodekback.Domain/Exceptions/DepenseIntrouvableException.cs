namespace kodekback.Domain.Exceptions;

public class DepenseIntrouvableException : Exception
{
    public DepenseIntrouvableException()
        : base("La dépense est introuvable") { }
}