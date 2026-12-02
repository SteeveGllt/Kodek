using System.ComponentModel.DataAnnotations;

namespace kodekback.Dtos.Auth;

public class ConnexionDto
{
    [EmailAddress]
    [MaxLength(256)]
    public required string Email { get; set; }
    public required string MotDePasse { get; set; }
}