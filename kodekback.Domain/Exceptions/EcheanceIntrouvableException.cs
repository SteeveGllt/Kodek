namespace kodekback.Domain.Exceptions;

public class EcheanceIntrouvableException : Exception
{
    public EcheanceIntrouvableException()
        : base("L'échéance est introuvable") { }
}
