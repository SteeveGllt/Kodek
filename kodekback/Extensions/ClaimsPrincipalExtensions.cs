using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace kodekback.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUtilisateurId(this ClaimsPrincipal utilisateur)
    {
        var valeur = utilisateur.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (!int.TryParse(valeur, out var id))
        {
            throw new InvalidOperationException("Claim 'sub' absent ou invalide. [Authorize] oublié sur le contrôleur ?");
        }
        
        return id;
    }
}