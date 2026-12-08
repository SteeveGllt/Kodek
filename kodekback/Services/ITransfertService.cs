using kodekback.Dtos.Transferts;

namespace kodekback.Services;

public interface ITransfertService
{
    Task<List<TransfertReponseDto>> ListerAsync(int annee, int mois, int utilisateurId);
    Task<TransfertReponseDto> ObtenirAsync(int transfertId, int utilisateurId);
    Task<TransfertReponseDto> CreerAsync(TransfertRequeteDto dto, int utilisateurId);
    Task<TransfertReponseDto> ModifierAsync(int transfertId, TransfertRequeteDto dto, int utilisateurId);
    Task SupprimerAsync(int transfertId, int utilisateurId);
}
