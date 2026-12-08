using kodekback.Domain.Calculs;
using kodekback.Application.Abstractions;
using kodekback.Application.Dtos.Comptes;
using kodekback.Domain.Entities;
using kodekback.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace kodekback.Application.Services;

public class CompteService : ICompteService
{
    private readonly IAppDbContext _context;

    public CompteService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CompteReponseDto>> ListerAsync(int utilisateurId)
    {
        var comptes = await _context.Comptes
            .Where(c => c.UtilisateurId == utilisateurId)
            .ToListAsync();

        var resultat = new List<CompteReponseDto>();
        foreach (var compte in comptes)
        {
            var solde = await CalculerSoldeAsync(compte);
            resultat.Add(VersDto(compte, solde));
        }
        return resultat;
    }

    public async Task<CompteReponseDto> ObtenirAsync(int compteId, int utilisateurId)
    {
        var compte = await TrouverCompteAsync(compteId, utilisateurId);

        var solde = await CalculerSoldeAsync(compte);

        return VersDto(compte, solde);
    }

    public async Task<CompteReponseDto> CreerAsync(CompteRequeteDto dto, int utilisateurId)
    {
        var compte = new Compte
        {
            UtilisateurId = utilisateurId,
            Nom = dto.Nom,
            TypeCompte = dto.TypeCompte,
            SoldeInitial = dto.SoldeInitial,
            Couleur = dto.Couleur
        };

        _context.Comptes.Add(compte);
        await _context.SaveChangesAsync();

        return VersDto(compte, compte.SoldeInitial);
    }

    public async Task<CompteReponseDto> ModifierAsync(int compteId, CompteRequeteDto dto, int utilisateurId)
    {
        var compte = await TrouverCompteAsync(compteId, utilisateurId);

        compte.Nom = dto.Nom;
        compte.TypeCompte = dto.TypeCompte;
        compte.SoldeInitial = dto.SoldeInitial;
        compte.Couleur = dto.Couleur;

        await _context.SaveChangesAsync();

        var solde = await CalculerSoldeAsync(compte);

        return VersDto(compte, solde);
    }

    public async Task SupprimerAsync(int compteId, int utilisateurId)
    {
        var compte = await TrouverCompteAsync(compteId, utilisateurId);

        var aDesVirements = await _context.Virements
            .AnyAsync(v => v.CompteSourceId == compteId || v.CompteDestinationId == compteId);

        var aDesTransferts = await _context.Transferts
            .AnyAsync(t => t.EnveloppeSource!.CompteId == compteId || t.EnveloppeDestination!.CompteId == compteId);

        if (aDesVirements || aDesTransferts)
        {
            throw new CompteNonSupprimableException();
        }

        _context.Comptes.Remove(compte);
        await _context.SaveChangesAsync();
    }

    private async Task<decimal> CalculerSoldeAsync(Compte compte)
    {
        var revenus = await _context.Revenus
            .Where(r => r.CompteId == compte.Id)
            .SumAsync(r => r.Montant);

        var virementsEntrants = await _context.Virements
            .Where(v => v.CompteDestinationId == compte.Id)
            .SumAsync(v => v.Montant);

        var virementsSortants = await _context.Virements
            .Where(v => v.CompteSourceId == compte.Id)
            .SumAsync(v => v.Montant);

        var depenses = await _context.Depenses
            .Where(d => d.Enveloppe!.CompteId == compte.Id)
            .SumAsync(d => d.Montant);

        return CalculSolde.Calculer(
            soldeInitial: compte.SoldeInitial,
            revenus: revenus,
            depenses: depenses,
            virementsEntrants: virementsEntrants,
            virementsSortants: virementsSortants);
    }

    private static CompteReponseDto VersDto(Compte compte, decimal solde)
    {
        return new CompteReponseDto
        {
            Id = compte.Id,
            Nom = compte.Nom,
            TypeCompte = compte.TypeCompte,
            SoldeInitial = compte.SoldeInitial,
            Couleur = compte.Couleur,
            Solde = solde
        };
    }

    private async Task<Compte> TrouverCompteAsync(int compteId, int utilisateurId)
    {
        var compte = await _context.Comptes
            .FirstOrDefaultAsync(c => c.Id == compteId && c.UtilisateurId == utilisateurId);

        if (compte is null)
        {
            throw new CompteIntrouvableException();
        }

        return compte;
    }
}