using kodekback.Application.Dtos.Virements;

namespace kodekback.Application.Services;

public interface IVirementService
{
    Task<List<VirementReponseDto>> ListerAsync(int annee, int mois, int utilisateurId);
    Task<VirementReponseDto> ObtenirAsync(int virementId, int utilisateurId);
    Task<VirementReponseDto> CreerAsync(VirementRequeteDto dto, int utilisateurId);
    Task<VirementReponseDto> ModifierAsync(int virementId, VirementRequeteDto dto, int utilisateurId);
    Task SupprimerAsync(int virementId, int utilisateurId);
}
