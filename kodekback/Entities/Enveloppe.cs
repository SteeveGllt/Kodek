using kodekback.Entities.Enums;


namespace kodekback.Entities;

public class Enveloppe
{
    public int Id {get; set;}
    public required string Nom {get; set;}
    public TypeEnveloppe TypeEnveloppe {get; set;} = TypeEnveloppe.Mensuelle;
    public decimal BudgetDefaut {get; set;}
    public required string Couleur {get; set;}
    public string Icone {get; set;} = string.Empty;
    public int Ordre {get; set;}
    public bool Archivee {get; set;}


    public int UtilisateurId {get; set;}
    public Utilisateur? Utilisateur {get; set;}
    public int CompteId {get; set;}
    public Compte? Compte {get; set;}
    
    public List<Depense> Depenses {get; set;} = [];
    public List<Echeance> Echeances {get; set;} = [];
    public List<Transfert> TransfertsSortants { get; set; } = [];
    public List<Transfert> TransfertsEntrants { get; set; } = [];
    public List<Allocation> Allocations {get; set;} = [];
}