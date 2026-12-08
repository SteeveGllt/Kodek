using kodekback.Domain.Calculs;
using kodekback.Domain.Entities.Enums;

namespace kodekback.Tests;

public class CalculResteTests
{
    // Petit raccourci pour créer un mouvement lisiblement dans les tests
    private static MouvementMensuel Mouvement(int annee, int mois, decimal alloue = 0m, decimal entrants = 0m, decimal sortants = 0m, decimal depenses = 0m)
        => new(annee, mois, alloue, entrants, sortants, depenses);

    [Fact]
    public void Mensuelle_CompteSeulementLeMoisDemande()
    {
        // Arrange
        var mouvements = new[]
        {
            Mouvement(2026, 11, alloue: 500m, depenses: 100m),
            Mouvement(2026, 12, alloue: 300m, depenses: 50m),
            Mouvement(2027, 1, alloue: 1000m)
        };

        // Act
        var reste = CalculReste.Calculer(TypeEnveloppe.Mensuelle, mouvements, 2026, 12);

        // Assert
        Assert.Equal(250m, reste);
    }

    [Fact]
    public void Mensuelle_PrendEnCompteLesTransferts()
    {
        var mouvements = new[]
        {
            Mouvement(2026, 12, alloue: 200m, entrants: 50m, sortants: 30m, depenses: 100m)
        };

        var reste = CalculReste.Calculer(TypeEnveloppe.Mensuelle, mouvements, 2026, 12);

        Assert.Equal(120m, reste);
    }

    [Fact]
    public void Cumulative_AdditionneLesMoisPrecedents()
    {
        var mouvements = new[]
        {
            Mouvement(2026, 10, alloue: 100m),
            Mouvement(2026, 11, alloue: 100m, depenses: 30m),
            Mouvement(2026, 12, alloue: 100m)
        };

        var reste = CalculReste.Calculer(TypeEnveloppe.Cumulative, mouvements, 2026, 12);

        Assert.Equal(270m, reste);
    }

    [Fact]
    public void Cumulative_IgnoreLesMoisSuivants()
    {
        var mouvements = new[]
        {
            Mouvement(2026, 11, alloue: 100m),
            Mouvement(2026, 12, alloue: 100m),
            Mouvement(2027, 1, alloue: 500m)
        };

        var reste = CalculReste.Calculer(TypeEnveloppe.Cumulative, mouvements, 2026, 11);

        Assert.Equal(100m, reste);
    }

    [Fact]
    public void Cumulative_FonctionneAuChangementDAnnee()
    {
        // Décembre 2026 doit compter pour janvier 2027, même si 12 > 1
        var mouvements = new[]
        {
            Mouvement(2026, 12, alloue: 200m),
            Mouvement(2027, 1, alloue: 100m, depenses: 50m)
        };

        var reste = CalculReste.Calculer(TypeEnveloppe.Cumulative, mouvements, 2027, 1);

        Assert.Equal(250m, reste);
    }

    [Theory]
    [InlineData(TypeEnveloppe.Mensuelle)]
    [InlineData(TypeEnveloppe.Cumulative)]
    public void Reste_PeutEtreNegatif(TypeEnveloppe type)
    {
        var mouvements = new[]
        {
            Mouvement(2026, 12, alloue: 100m, depenses: 150m)
        };

        var reste = CalculReste.Calculer(type, mouvements, 2026, 12);

        Assert.Equal(-50m, reste);
    }

    [Theory]
    [InlineData(TypeEnveloppe.Mensuelle)]
    [InlineData(TypeEnveloppe.Cumulative)]
    public void SansMouvement_ResteEgalZero(TypeEnveloppe type)
    {
        var reste = CalculReste.Calculer(type, [], 2026, 12);

        Assert.Equal(0m, reste);
    }

    [Fact]
    public void TypeInconnu_LeveUneException()
    {
        var typeInvalide = (TypeEnveloppe)99;

        Assert.Throws<ArgumentOutOfRangeException>(
            () => CalculReste.Calculer(typeInvalide, [], 2026, 12));
    }
}
