namespace kodekback.Domain.Exceptions;

public class RevenuIntrouvableException : Exception
{
    public RevenuIntrouvableException()
        : base("Le revenu est introuvable") { }
}