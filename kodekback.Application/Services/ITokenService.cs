using kodekback.Domain.Entities;

namespace kodekback.Application.Services;

public interface ITokenService
{
    string GenererToken(Utilisateur utilisateur);
}