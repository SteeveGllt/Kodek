namespace kodekback.Exceptions;

public class EmailDejaUtiliseException : Exception
{
    public EmailDejaUtiliseException()
        : base("Cet email est déjà utilisé") { }
}