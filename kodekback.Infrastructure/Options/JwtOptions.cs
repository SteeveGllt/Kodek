namespace kodekback.Infrastructure.Options;

public class JwtOptions
{
    public required string Cle { get; set; }
    public required string Issuer { get; set; }
    public required string Audience { get; set; }
    public int DureeMinutes { get; set; }
}