using kodekback.Application.Abstractions;
using kodekback.Application.Dtos.Auth;
using kodekback.Domain.Entities;
using kodekback.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Application.Services;

public class AuthService : IAuthService
{
    private readonly IAppDbContext _context;
    private readonly IPasswordHasher<Utilisateur> _hasher;
    private readonly ITokenService _tokenService;

    public AuthService(IAppDbContext context, IPasswordHasher<Utilisateur> hasher, ITokenService tokenService)
    {
        _context = context;
        _hasher = hasher;
        _tokenService = tokenService;
    }

    public async Task<AuthReponseDto> InscrireAsync(InscriptionDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var prenom = dto.Prenom.Trim();

        if (await _context.Utilisateurs.AnyAsync(u => u.Email == email))
        {
            throw new EmailDejaUtiliseException();
        }

        var utilisateur = new Utilisateur { Email = email, Prenom = prenom, MotDePasseHash = "" };
        utilisateur.MotDePasseHash = _hasher.HashPassword(utilisateur, dto.MotDePasse);

        _context.Utilisateurs.Add(utilisateur);
        await _context.SaveChangesAsync();

        var token = _tokenService.GenererToken(utilisateur);

        return new AuthReponseDto { Token = token, Prenom = utilisateur.Prenom };

    }

    public async Task<AuthReponseDto> ConnexionAsync(ConnexionDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var utilisateur = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == email);

        if (utilisateur is null)
        {
            throw new EmailOuMotDePasseInvalideException();
        }

        var resultat = _hasher.VerifyHashedPassword(utilisateur, utilisateur.MotDePasseHash, dto.MotDePasse);

        if (resultat == PasswordVerificationResult.Failed)
        {
            throw new EmailOuMotDePasseInvalideException();
        }

        var token = _tokenService.GenererToken(utilisateur);
        return new AuthReponseDto { Token = token, Prenom = utilisateur.Prenom };
    }
}