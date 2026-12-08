using kodekback.Application.Dtos.Depenses;

namespace kodekback.Application.Services;

public interface IDepenseService
{
    Task<List<DepenseReponseDto>> ListerAsync(int annee, int mois, int utilisateurId);
    Task<DepenseReponseDto> ObtenirAsync(int depenseId, int utilisateurId);
    Task<DepenseReponseDto> CreerAsync(DepenseRequeteDto dto, int utilisateurId);
    Task<DepenseReponseDto> ModifierAsync(int depenseId, DepenseRequeteDto dto, int utilisateurId);
    Task SupprimerAsync(int depenseId, int utilisateurId);
}