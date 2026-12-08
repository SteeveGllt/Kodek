using System.ComponentModel.DataAnnotations;

namespace kodekback.Application.Dtos.Auth;

public class InscriptionDto
{
    [EmailAddress]
    [MaxLength(256)]
    public required string Email { get; set; }

    [MinLength(8)]
    public required string MotDePasse { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Prenom { get; set; }
}