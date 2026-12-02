using kodekback.Dtos.Auth;

namespace kodekback.Services;

public interface IAuthService
{
    Task<AuthReponseDto> InscrireAsync(InscriptionDto dto);
    Task<AuthReponseDto> ConnexionAsync(ConnexionDto dto);
}