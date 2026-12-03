namespace kodekback.Exceptions;

public class EnveloppeIntrouvableException : Exception
{
    public EnveloppeIntrouvableException()
        : base("L'enveloppe est introuvable") { }
}