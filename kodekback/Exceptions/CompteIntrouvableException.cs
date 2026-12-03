namespace kodekback.Exceptions;

public class CompteIntrouvableException : Exception
{
    public CompteIntrouvableException()
        : base("Le compte est introuvable") { }
}