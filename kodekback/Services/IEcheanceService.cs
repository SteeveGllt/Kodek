using kodekback.Dtos.Depenses;
using kodekback.Dtos.Echeances;

namespace kodekback.Services;

public interface IEcheanceService
{
    Task<List<EcheanceReponseDto>> ListerAsync(int utilisateurId);
    Task<EcheanceReponseDto> ObtenirAsync(int echeanceId, int utilisateurId);
    Task<EcheanceReponseDto> CreerAsync(EcheanceRequeteDto dto, int utilisateurId);
    Task<EcheanceReponseDto> ModifierAsync(int echeanceId, EcheanceRequeteDto dto, int utilisateurId);
    Task SupprimerAsync(int echeanceId, int utilisateurId);
    Task<DepenseReponseDto> PreleverAsync(int echeanceId, PrelevementRequeteDto dto, int utilisateurId);
}
