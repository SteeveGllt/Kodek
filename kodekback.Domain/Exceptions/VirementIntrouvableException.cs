namespace kodekback.Domain.Exceptions;

public class VirementIntrouvableException : Exception
{
    public VirementIntrouvableException()
        : base("Le virement est introuvable") { }
}
