namespace kodekback.Domain.Exceptions;

public class EcheanceDejaPreleveeException : Exception
{
    public EcheanceDejaPreleveeException()
        : base("L'échéance a déjà été prélevée ce mois-ci") { }
}
