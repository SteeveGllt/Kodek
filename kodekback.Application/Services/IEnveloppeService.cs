using kodekback.Application.Dtos.Enveloppes;

namespace kodekback.Application.Services;

public interface IEnveloppeService
{
    Task<List<EnveloppeReponseDto>> ListerAsync(bool archivees, int utilisateurId);
    Task<EnveloppeReponseDto> ObtenirAsync(int enveloppeId, int utilisateurId);
    Task<EnveloppeReponseDto> CreerAsync(EnveloppeRequeteDto dto, int utilisateurId);
    Task<EnveloppeReponseDto> ModifierAsync(int enveloppeId, EnveloppeRequeteDto dto, int utilisateurId);
    Task SupprimerAsync(int enveloppeId, int utilisateurId);
    Task<EnveloppeReponseDto> ArchiverAsync(int enveloppeId, int utilisateurId);
    Task<EnveloppeReponseDto> DesarchiverAsync(int enveloppeId, int utilisateurId);
}