using kodekback.Application.Abstractions;
using kodekback.Application.Dtos.Depenses;
using kodekback.Application.Dtos.Echeances;
using kodekback.Domain.Entities;
using kodekback.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Application.Services;

public class EcheanceService : IEcheanceService
{
    private readonly IAppDbContext _context;

    public EcheanceService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<EcheanceReponseDto>> ListerAsync(int utilisateurId)
    {
        var echeances = await _context.Echeances
            .Where(e => e.Enveloppe!.Compte!.UtilisateurId == utilisateurId)
            .OrderBy(e => e.JourDuMois)
            .ToListAsync();

        return echeances.Select(VersDto).ToList();
    }

    public async Task<EcheanceReponseDto> ObtenirAsync(int echeanceId, int utilisateurId)
    {
        var echeance = await TrouverEcheanceAsync(echeanceId, utilisateurId);
        return VersDto(echeance);
    }

    public async Task<EcheanceReponseDto> CreerAsync(EcheanceRequeteDto dto, int utilisateurId)
    {
        await VerifierEnveloppeAsync(dto.EnveloppeId, utilisateurId);

        var echeance = new Echeance
        {
            Nom = dto.Nom,
            Montant = dto.Montant,
            JourDuMois = dto.JourDuMois,
            Active = dto.Active,
            EnveloppeId = dto.EnveloppeId
        };

        _context.Echeances.Add(echeance);
        await _context.SaveChangesAsync();

        return VersDto(echeance);
    }

    public async Task<EcheanceReponseDto> ModifierAsync(int echeanceId, EcheanceRequeteDto dto, int utilisateurId)
    {
        var echeance = await TrouverEcheanceAsync(echeanceId, utilisateurId);
        await VerifierEnveloppeAsync(dto.EnveloppeId, utilisateurId);

        echeance.Nom = dto.Nom;
        echeance.Montant = dto.Montant;
        echeance.JourDuMois = dto.JourDuMois;
        echeance.Active = dto.Active;
        echeance.EnveloppeId = dto.EnveloppeId;

        await _context.SaveChangesAsync();

        return VersDto(echeance);
    }

    public async Task SupprimerAsync(int echeanceId, int utilisateurId)
    {
        var echeance = await TrouverEcheanceAsync(echeanceId, utilisateurId);

        _context.Echeances.Remove(echeance);
        await _context.SaveChangesAsync();
    }

    public async Task<DepenseReponseDto> PreleverAsync(int echeanceId, PrelevementRequeteDto dto, int utilisateurId)
    {
        var echeance = await TrouverEcheanceAsync(echeanceId, utilisateurId);

        var date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);

        await VerifierPasDejaPreleveeAsync(echeance.Id, date);

        var depense = new Depense
        {
            Montant = echeance.Montant,
            Date = date,
            Note = echeance.Nom,
            EnveloppeId = echeance.EnveloppeId,
            EcheanceId = echeance.Id
        };

        _context.Depenses.Add(depense);
        await _context.SaveChangesAsync();

        return DepenseVersDto(depense);
    }

    private async Task<Echeance> TrouverEcheanceAsync(int echeanceId, int utilisateurId)
    {
        var echeance = await _context.Echeances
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