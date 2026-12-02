using kodekback.Entities;

namespace kodekback.Services;

public interface ITokenService
{
    string GenererToken(Utilisateur utilisateur);
}