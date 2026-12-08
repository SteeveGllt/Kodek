namespace kodekback.Domain.Exceptions;

public class EmailDejaUtiliseException : Exception
{
    public EmailDejaUtiliseException()
        : base("Cet email est déjà utilisé") { }
}