using System.Security.Claims;
using System.Text;
using kodekback.Application.Services;
using kodekback.Domain.Entities;
using kodekback.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace kodekback.Infrastructure.Services;

public class TokenService : ITokenService
{
    private readonly JwtOptions _options;

    public TokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public string GenererToken(Utilisateur utilisateur)
    {
        var cle = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Cle));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, utilisateur.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, utilisateur.Email)
        };

        var descripteur = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Expires = DateTime.UtcNow.AddMinutes(_options.DureeMinutes),
            SigningCredentials = new SigningCredentials(cle, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descripteur);
    }
}