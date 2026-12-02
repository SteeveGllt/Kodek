using kodekback.Dtos.Auth;

namespace kodekback.Services;

public interface IAuthService
{
    Task InscrireAsync(InscriptionDto dto);
}