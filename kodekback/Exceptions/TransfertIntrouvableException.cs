namespace kodekback.Exceptions;

public class TransfertIntrouvableException : Exception
{
    public TransfertIntrouvableException()
        : base("Le transfert est introuvable") { }
}
