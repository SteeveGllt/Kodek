using kodekback.Data;
using kodekback.Data.Configurations;
using kodekback.Dtos.Depenses;
using kodekback.Dtos.Echeances;
using kodekback.Entities;
using kodekback.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Services;

public class EcheanceService : IEcheanceService
{
    private readonly AppDbContext _context;

    public EcheanceService(AppDbContext context)
    {
        _context = context;
    }

    Task<List<EcheanceReponseDto>> ListerAsync(int utilisateurId);
    Task<EcheanceReponseDto> ObtenirAsync(int echeanceId, int utilisateurId);
    Task<EcheanceReponseDto> CreerAsync(EcheanceRequeteDto dto, int utilisateurId);
    Task<EcheanceReponseDto> ModifierAsync(int echeanceId, EcheanceRequeteDto dto, int utilisateurId);
    Task SupprimerAsync(int echeanceId, int utilisateurId);
    Task<DepenseReponseDto> PreleverAsync(int echeanceId, PrelevementRequeteDto dto, int utilisateurId);

    private async Task<Echeance> TrouverEcheanceAsync(int echeanceId, int utilisateurId)
    {
        var echeance = await _context.Echeances
            .Include(e => e.Depenses)
            .FirstOrDefaultAsync(e => e.Id == echeanceId && e.Enveloppe!.Compte!.UtilisateurId == utilisateurId);

        if (echeance is null)
        {
            throw new EcheanceIntrouvableException();
        }

        return echeance;
    }
    private async Task VerifierEnveloppeAsync(int enveloppeId, int utilisateurId)
    {
        if (!await _context.Enveloppes.AnyAsync(e => e.Id == enveloppeId && e.Compte!.UtilisateurId == utilisateurId))
        {
            throw new EnveloppeIntrouvableException();
        }
    }
    private async Task VerifierPasDejaPreleveeAsync(int echeanceId, DateTime date)
{
    if (await _context.Depenses.AnyAsync(d => d.EcheanceId == echeanceId
        && d.Date.Year == date.Year
        && d.Date.Month == date.Month))
    {
        throw new EcheanceDejaPreleveeException();
    }
}
    private static EcheanceReponseDto VersDto(Echeance echeance)
    {
        return new EcheanceReponseDto
        {
            Id = echeance.Id,
            Nom = echeance.Nom,
            Montant = echeance.Montant,
            JourDuMois = echeance.JourDuMois,
            Active = echeance.Active,
            EnveloppeId = echeance.EnveloppeId
        };
    }
    private static DepenseReponseDto DepenseVersDto(Depense depense)
    {
        return new DepenseReponseDto
        {
            Id = depense.Id,
            Montant = depense.Montant,
            Date = depense.Date,
            Note = depense.Note,
            EnveloppeId = depense.EnveloppeId
        };
    }
}