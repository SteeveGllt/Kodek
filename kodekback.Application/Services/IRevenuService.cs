using kodekback.Application.Dtos.Revenus;

namespace kodekback.Application.Services;

public interface IRevenuService
{
    Task<List<RevenuReponseDto>> ListerAsync(int annee, int mois, int utilisateurId);
    Task<RevenuReponseDto> ObtenirAsync(int revenuId, int utilisateurId);
    Task<RevenuReponseDto> CreerAsync(RevenuRequeteDto dto, int utilisateurId);
    Task<RevenuReponseDto> ModifierAsync(int revenuId, RevenuRequeteDto dto, int utilisateurId);
    Task SupprimerAsync(int revenuId, int utilisateurId);
}