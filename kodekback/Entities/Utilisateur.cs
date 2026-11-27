using kodekback.Entities.Enums;

namespace kodekback.Entities;

public class Utilisateur
{
    public int Id {get; set;}
    public required string Email {get; set;}
    public required string MotDePasseHash {get; set;}
    public required string Prenom {get; set;}
    public string CouleurTheme {get; set;} = "#17795E";
    public ModeTheme ModeTheme {get; set;} = ModeTheme.Systeme;
    public DateTime DateCreation {get; set;} = DateTime.UtcNow;


    public List<Compte> Comptes {get; set;} = [];
    public List<Enveloppe> Enveloppes {get; set;} = [];
    public List<BudgetMensuel> BudgetsMensuels {get; set;} = [];
}