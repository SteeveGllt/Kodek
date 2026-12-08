using kodekback.Application.Abstractions;
using kodekback.Application.Dtos.Transferts;
using kodekback.Domain.Entities;
using kodekback.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Application.Services;

public class TransfertService : ITransfertService
{
    private readonly IAppDbContext _context;

    public TransfertService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TransfertReponseDto>> ListerAsync(int annee, int mois, int utilisateurId)
    {
        var transferts = await _context.Transferts
            .Where(t => t.Date.Year == annee && t.Date.Month == mois && t.EnveloppeSource!.Compte!.UtilisateurId == utilisateurId)
            .OrderByDescending(t => t.Date)
            .ToListAsync();

        return transferts.Select(VersDto).ToList();
    }

    public async Task<TransfertReponseDto> ObtenirAsync(int transfertId, int utilisateurId)
    {
        var transfert = await TrouverTransfertAsync(transfertId, utilisateurId);

        return VersDto(transfert);
    }

    public async Task<TransfertReponseDto> CreerAsync(TransfertRequeteDto dto, int utilisateurId)
    {
        var enveloppeSource = await TrouverEnveloppeAsync(dto.EnveloppeSourceId, utilisateurId);
        var enveloppeDestination = await TrouverEnveloppeAsync(dto.EnveloppeDestinationId, utilisateurId);

        if (enveloppeSource.CompteId != enveloppeDestination.CompteId)
        {
            throw new TransfertEntreComptesException();
        }

        var transfert = new Transfert
        {
            Montant = dto.Montant,
            Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
            EnveloppeSourceId = dto.EnveloppeSourceId,
            EnveloppeDestinationId = dto.EnveloppeDestinationId
        };

        _context.Transferts.Add(transfert);
        await _context.SaveChangesAsync();

        return VersDto(transfert);
    }

    public async Task<TransfertReponseDto> ModifierAsync(int transfertId, TransfertRequeteDto dto, int utilisateurId)
    {
        var transfert = await TrouverTransfertAsync(transfertId, utilisateurId);

        var enveloppeSource = await TrouverEnveloppeAsync(dto.EnveloppeSourceId, utilisateurId);
        var enveloppeDestination = await TrouverEnveloppeAsync(dto.EnveloppeDestinationId, utilisateurId);

        if (enveloppeSource.CompteId != enveloppeDestination.CompteId)
        {
            throw new TransfertEntreComptesException();
        }

        transfert.Montant = dto.Montant;
        transfert.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
        transfert.EnveloppeSourceId = dto.EnveloppeSourceId;
        transfert.EnveloppeDestinationId = dto.EnveloppeDestinationId;

        await _context.SaveChangesAsync();

        return VersDto(transfert);
    }

    public async Task SupprimerAsync(int transfertId, int utilisateurId)
    {
        var transfert = await TrouverTransfertAsync(transfertId, utilisateurId);

        _context.Transferts.Remove(transfert);
        await _context.SaveChangesAsync();
    }

    private async Task<Transfert> TrouverTransfertAsync(int transfertId, int utilisateurId)
    {
        var transfert = await _context.Transferts
            .FirstOrDefaultAsync(t => t.Id == transfertId && t.EnveloppeSource!.Compte!.UtilisateurId == utilisateurId);

        if (transfert is null)
        {
            throw new TransfertIntrouvableException();
        }

        return transfert;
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

    private static TransfertReponseDto VersDto(Transfert transfert)
    {
        return new TransfertReponseDto
        {
            Id = transfert.Id,
            Montant = transfert.Montant,
            Date = transfert.Date,
            EnveloppeSourceId = transfert.EnveloppeSourceId,
            EnveloppeDestinationId = transfert.EnveloppeDestinationId
        };
    }
}