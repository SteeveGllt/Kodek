using kodekback.Domain.Entities.Enums;

namespace kodekback.Domain.Entities;

public class Compte
{
    public int Id { get; set; }
    public required string Nom { get; set; }
    public TypeCompte TypeCompte { get; set; } = TypeCompte.Courant;
    public decimal SoldeInitial { get; set; }
    public required string Couleur { get; set; }

    public int UtilisateurId { get; set; }
    public Utilisateur? Utilisateur { get; set; }

    public List<Enveloppe> Enveloppes { get; set; } = [];
    public List<Virement> VirementsSortants { get; set; } = [];
    public List<Virement> VirementsEntrants { get; set; } = [];
    public List<Revenu> Revenus { get; set; } = [];
}