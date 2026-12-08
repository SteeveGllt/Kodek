using kodekback.Application.Dtos.Comptes;

namespace kodekback.Application.Services;

public interface ICompteService
{
    Task<List<CompteReponseDto>> ListerAsync(int utilisateurId);
    Task<CompteReponseDto> ObtenirAsync(int compteId, int utilisateurId);
    Task<CompteReponseDto> CreerAsync(CompteRequeteDto dto, int utilisateurId);
    Task<CompteReponseDto> ModifierAsync(int compteId, CompteRequeteDto dto, int utilisateurId);
    Task SupprimerAsync(int compteId, int utilisateurId);
}