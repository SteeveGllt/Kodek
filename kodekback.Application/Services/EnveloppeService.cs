using kodekback.Application.Abstractions;
using kodekback.Application.Dtos.Comptes;
using kodekback.Application.Dtos.Enveloppes;
using kodekback.Domain.Entities;
using kodekback.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Application.Services;

public class EnveloppeService : IEnveloppeService
{
    private readonly IAppDbContext _context;

    public EnveloppeService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<EnveloppeReponseDto>> ListerAsync(bool archivees, int utilisateurId)
    {
        var enveloppes = await _context.Enveloppes
            .Where(e => e.Compte!.UtilisateurId == utilisateurId && e.Archivee == archivees)
            .OrderBy(e => e.Ordre)
            .ToListAsync();

        return enveloppes.Select(VersDto).ToList();
    }

    public async Task<EnveloppeReponseDto> ObtenirAsync(int enveloppeId, int utilisateurId)
    {
        var enveloppe = await TrouverEnveloppeAsync(enveloppeId, utilisateurId);
        return VersDto(enveloppe);
    }

    public async Task<EnveloppeReponseDto> CreerAsync(EnveloppeRequeteDto dto, int utilisateurId)
    {
        await VerifierCompteAsync(dto.CompteId, utilisateurId);

        var enveloppe = new Enveloppe
        {
            Nom = dto.Nom,
            TypeEnveloppe = dto.TypeEnveloppe,
            BudgetDefaut = dto.BudgetDefaut,
            Couleur = dto.Couleur,
            Icone = dto.Icone,
            Ordre = dto.Ordre,
            CompteId = dto.CompteId
        };

        _context.Enveloppes.Add(enveloppe);
        await _context.SaveChangesAsync();

        return VersDto(enveloppe);
    }

    public async Task<EnveloppeReponseDto> ModifierAsync(int enveloppeId, EnveloppeRequeteDto dto, int utilisateurId)
    {
        var enveloppe = await TrouverEnveloppeAsync(enveloppeId, utilisateurId);
        await VerifierCompteAsync(dto.CompteId, utilisateurId);

        enveloppe.Nom = dto.Nom;
        enveloppe.TypeEnveloppe = dto.TypeEnveloppe;
        enveloppe.BudgetDefaut = dto.BudgetDefaut;
        enveloppe.Couleur = dto.Couleur;
        enveloppe.Icone = dto.Icone;
        enveloppe.Ordre = dto.Ordre;
        enveloppe.CompteId = dto.CompteId;

        await _context.SaveChangesAsync();

        return VersDto(enveloppe);
    }

    public async Task SupprimerAsync(int enveloppeId, int utilisateurId)
    {
        var enveloppe = await TrouverEnveloppeAsync(enveloppeId, utilisateurId);

        var aDesTransferts = await _context.Transferts
            .AnyAsync(t => t.EnveloppeSourceId == enveloppeId || t.EnveloppeDestinationId == enveloppeId);

        if (aDesTransferts)
        {
            throw new EnveloppeNonSupprimableException();
        }

        _context.Enveloppes.Remove(enveloppe);
        await _context.SaveChangesAsync();
    }

    public async Task<EnveloppeReponseDto> ArchiverAsync(int enveloppeId, int utilisateurId)
    {
        var enveloppe = await TrouverEnveloppeAsync(enveloppeId, utilisateurId);

        enveloppe.Archivee = true;

        await _context.SaveChangesAsync();

        return VersDto(enveloppe);
    }

    public async Task<EnveloppeReponseDto> DesarchiverAsync(int enveloppeId, int utilisateurId)
    {
        var enveloppe = await TrouverEnveloppeAsync(enveloppeId, utilisateurId);

        enveloppe.Archivee = false;

        await _context.SaveChangesAsync();

        return VersDto(enveloppe);
    }

    private async Task VerifierCompteAsync(int compteId, int utilisateurId)
    {
        if (!await _context.Comptes.AnyAsync(c => c.Id == compteId && c.UtilisateurId == utilisateurId))
        {
            throw new CompteIntrouvableException();
        }
    }

    private static EnveloppeReponseDto VersDto(Enveloppe enveloppe)
    {
        return new EnveloppeReponseDto
        {
            Id = enveloppe.Id,
            Nom = enveloppe.Nom,
            TypeEnveloppe = enveloppe.TypeEnveloppe,
            BudgetDefaut = enveloppe.BudgetDefaut,
            Couleur = enveloppe.Couleur,
            Icone = enveloppe.Icone,
            Ordre = enveloppe.Ordre,
            Archivee = enveloppe.Archivee,
            CompteId = enveloppe.CompteId
        };
    }

    private async Task<Enveloppe> TrouverEnveloppeAsync(int enveloppeId, int utilisateurId)
    {
        var enveloppe = await _context.Enveloppes
            .FirstOrDefaultAsync(e => e.Id == enveloppeId && e.Compte!.UtilisateurId == utilisateurId);

        if (enveloppe is null)
        {
            throw new EnveloppeIntrouvableException();
        }

        return enveloppe;
    }
}