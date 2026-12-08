using kodekback.Application.Abstractions;
using kodekback.Application.Dtos.Depenses;
using kodekback.Domain.Entities;
using kodekback.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Application.Services;

public class DepenseService : IDepenseService
{
    private readonly IAppDbContext _context;

    public DepenseService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DepenseReponseDto>> ListerAsync(int annee, int mois, int utilisateurId)
    {
        var depenses = await _context.Depenses
            .Where(d => d.Date.Year == annee && d.Date.Month == mois && d.Enveloppe!.Compte!.UtilisateurId == utilisateurId)
            .OrderByDescending(d => d.Date)
            .ToListAsync();

        return depenses.Select(VersDto).ToList();
    }

    public async Task<DepenseReponseDto> ObtenirAsync(int depenseId, int utilisateurId)
    {
        var depense = await TrouverDepenseAsync(depenseId, utilisateurId);

        return VersDto(depense);
    }

    public async Task<DepenseReponseDto> CreerAsync(DepenseRequeteDto dto, int utilisateurId)
    {
        await VerifierEnveloppeAsync(dto.EnveloppeId, utilisateurId);

        var depense = new Depense
        {
            Montant = dto.Montant,
            Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
            Note = dto.Note ?? string.Empty,
            EnveloppeId = dto.EnveloppeId
        };

        _context.Depenses.Add(depense);
        await _context.SaveChangesAsync();

        return VersDto(depense);
    }

    public async Task<DepenseReponseDto> ModifierAsync(int depenseId, DepenseRequeteDto dto, int utilisateurId)
    {
        var depense = await TrouverDepenseAsync(depenseId, utilisateurId);
        await VerifierEnveloppeAsync(dto.EnveloppeId, utilisateurId);

        depense.Montant = dto.Montant;
        depense.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
        depense.Note = dto.Note ?? string.Empty;
        depense.EnveloppeId = dto.EnveloppeId;

        await _context.SaveChangesAsync();

        return VersDto(depense);
    }

    public async Task SupprimerAsync(int depenseId, int utilisateurId)
    {
        var depense = await TrouverDepenseAsync(depenseId, utilisateurId);

        _context.Depenses.Remove(depense);
        await _context.SaveChangesAsync();
    }

    private async Task<Depense> TrouverDepenseAsync(int depenseId, int utilisateurId)
    {
        var depense = await _context.Depenses
            .FirstOrDefaultAsync(d => d.Id == depenseId && d.Enveloppe!.Compte!.UtilisateurId == utilisateurId);

        if (depense is null)
        {
            throw new DepenseIntrouvableException();
        }

        return depense;
    }

    private async Task VerifierEnveloppeAsync(int enveloppeId, int utilisateurId)
    {
        if (!await _context.Enveloppes.AnyAsync(e => e.Id == enveloppeId && e.Compte!.UtilisateurId == utilisateurId))
        {
            throw new EnveloppeIntrouvableException();
        }
    }

    private static DepenseReponseDto VersDto(Depense depense)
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