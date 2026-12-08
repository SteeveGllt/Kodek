using kodekback.Application.Abstractions;
using kodekback.Application.Dtos.Virements;
using kodekback.Domain.Entities;
using kodekback.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Application.Services;

public class VirementService : IVirementService
{
    private readonly IAppDbContext _context;

    public VirementService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<VirementReponseDto>> ListerAsync(int annee, int mois, int utilisateurId)
    {
        var virements = await _context.Virements
            .Where(v => v.Date.Year == annee && v.Date.Month == mois && v.CompteSource!.UtilisateurId == utilisateurId)
            .OrderByDescending(v => v.Date)
            .ToListAsync();

        return virements.Select(VersDto).ToList();
    }

    public async Task<VirementReponseDto> ObtenirAsync(int virementId, int utilisateurId)
    {
        var virement = await TrouverVirementAsync(virementId, utilisateurId);

        return VersDto(virement);
    }

    public async Task<VirementReponseDto> CreerAsync(VirementRequeteDto dto, int utilisateurId)
    {
        await VerifierCompteAsync(dto.CompteSourceId, utilisateurId);
        await VerifierCompteAsync(dto.CompteDestinationId, utilisateurId);

        var virement = new Virement
        {
            Montant = dto.Montant,
            Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
            CompteSourceId = dto.CompteSourceId,
            CompteDestinationId = dto.CompteDestinationId
        };

        _context.Virements.Add(virement);
        await _context.SaveChangesAsync();

        return VersDto(virement);
    }

    public async Task<VirementReponseDto> ModifierAsync(int virementId, VirementRequeteDto dto, int utilisateurId)
    {
        var virement = await TrouverVirementAsync(virementId, utilisateurId);
        await VerifierCompteAsync(dto.CompteSourceId, utilisateurId);
        await VerifierCompteAsync(dto.CompteDestinationId, utilisateurId);

        virement.Montant = dto.Montant;
        virement.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
        virement.CompteSourceId = dto.CompteSourceId;
        virement.CompteDestinationId = dto.CompteDestinationId;

        await _context.SaveChangesAsync();

        return VersDto(virement);
    }

    public async Task SupprimerAsync(int virementId, int utilisateurId)
    {
        var virement = await TrouverVirementAsync(virementId, utilisateurId);

        _context.Virements.Remove(virement);
        await _context.SaveChangesAsync();
    }

    private async Task<Virement> TrouverVirementAsync(int virementId, int utilisateurId)
    {
        var virement = await _context.Virements
            .FirstOrDefaultAsync(v => v.Id == virementId && v.CompteSource!.UtilisateurId == utilisateurId);

        if (virement is null)
        {
            throw new VirementIntrouvableException();
        }

        return virement;
    }

    private async Task VerifierCompteAsync(int compteId, int utilisateurId)
    {
        if (!await _context.Comptes.AnyAsync(c => c.Id == compteId && c.UtilisateurId == utilisateurId))
        {
            throw new CompteIntrouvableException();
        }
    }

    private static VirementReponseDto VersDto(Virement virement)
    {
        return new VirementReponseDto
        {
            Id = virement.Id,
            Montant = virement.Montant,
            Date = virement.Date,
            CompteSourceId = virement.CompteSourceId,
            CompteDestinationId = virement.CompteDestinationId
        };
    }
}