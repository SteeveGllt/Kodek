using kodekback.Application.Dtos.Auth;

namespace kodekback.Application.Services;

public interface IAuthService
{
    Task<AuthReponseDto> InscrireAsync(InscriptionDto dto);
    Task<AuthReponseDto> ConnexionAsync(ConnexionDto dto);
}