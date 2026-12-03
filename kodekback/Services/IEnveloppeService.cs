using kodekback.Dtos.Enveloppes;

namespace kodekback.Services;

public interface IEnveloppeService
{
    Task<List<EnveloppeReponseDto>> ListerAsync(int utilisateurId);
    Task<EnveloppeReponseDto> ObtenirAsync(int enveloppeId, int utilisateurId);
    Task<EnveloppeReponseDto> CreerAsync(EnveloppeRequeteDto dto, int utilisateurId);
    Task<EnveloppeReponseDto> ModifierAsync(int enveloppeId, EnveloppeRequeteDto dto, int utilisateurId);
    Task SupprimerAsync(int enveloppeId, int utilisateurId);
}