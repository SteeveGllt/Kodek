using kodekback.Application.Abstractions;
using kodekback.Application.Dtos.Revenus;
using kodekback.Domain.Entities;
using kodekback.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Application.Services;

public class RevenuService : IRevenuService
{
    private readonly IAppDbContext _context;

    public RevenuService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RevenuReponseDto>> ListerAsync(int annee, int mois, int utilisateurId)
    {
        var revenus = await _context.Revenus
            .Where(r => r.Date.Year == annee && r.Date.Month == mois && r.Compte!.UtilisateurId == utilisateurId)
            .OrderByDescending(r => r.Date)
            .ToListAsync();
        
        return revenus.Select(VersDto).ToList();
    }

    public async Task<RevenuReponseDto> ObtenirAsync(int revenuId, int utilisateurId)
    {
        var revenu = await TrouverRevenuAsync(revenuId, utilisateurId);

        return VersDto(revenu);
    }

    public async Task<RevenuReponseDto> CreerAsync(RevenuRequeteDto dto, int utilisateurId)
    {
        await VerifierCompteAsync(dto.CompteId, utilisateurId);

        var revenu = new Revenu
        {
            Libelle = dto.Libelle,
            Montant = dto.Montant,
            Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
            CompteId = dto.CompteId
        };

        _context.Revenus.Add(revenu);
        await _context.SaveChangesAsync();

        return VersDto(revenu);
    }

    public async Task<RevenuReponseDto> ModifierAsync(int revenuId, RevenuRequeteDto dto, int utilisateurId)
    {
        var revenu = await TrouverRevenuAsync(revenuId, utilisateurId);
        await VerifierCompteAsync(dto.CompteId, utilisateurId);

        revenu.Libelle = dto.Libelle;
        revenu.Montant = dto.Montant;
        revenu.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
        revenu.CompteId = dto.CompteId;

        await _context.SaveChangesAsync();
        
        return VersDto(revenu);
    }
    
    public async Task SupprimerAsync(int revenuId, int utilisateurId)
    {
        var revenu = await TrouverRevenuAsync(revenuId, utilisateurId);

        _context.Revenus.Remove(revenu);
        await _context.SaveChangesAsync();
    }

    private async Task<Revenu> TrouverRevenuAsync(int revenuId, int utilisateurId)
    {
        var revenu = await _context.Revenus
            .FirstOrDefaultAsync(r => r.Id == revenuId && r.Compte!.UtilisateurId == utilisateurId);

        if (revenu is null)
        {
            throw new RevenuIntrouvableException();
        }

        return revenu;
    }

    private async Task VerifierCompteAsync(int compteId, int utilisateurId)
    {
        if (!await _context.Comptes.AnyAsync(c => c.Id == compteId && c.UtilisateurId == utilisateurId))
        {
            throw new CompteIntrouvableException();
        }
    }

    private static RevenuReponseDto VersDto(Revenu revenu)
    {
        return new RevenuReponseDto
        {
            Id = revenu.Id,
            Libelle = revenu.Libelle,
            Montant = revenu.Montant,
            Date = revenu.Date,
            CompteId = revenu.CompteId
        };
    }
}