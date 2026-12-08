using kodekback.Domain.Calculs;

namespace kodekback.Tests;

public class CalculSoldeTests
{
    [Fact]
    public void SansMouvement_SoldeEgalSoldeInitial()
    {
        var solde = CalculSolde.Calculer(
            soldeInitial: 1000m,
            revenus: 0m,
            depenses: 0m,
            virementsEntrants: 0m,
            virementsSortants: 0m);

        Assert.Equal(1000m, solde);
    }

    [Fact]
    public void Revenus_AugmententLeSolde()
    {
        var solde = CalculSolde.Calculer(soldeInitial: 1000m, revenus: 200m, depenses: 0m, virementsEntrants: 0m, virementsSortants: 0m);

        Assert.Equal(1200m, solde);
    }

    [Fact]
    public void Depenses_DiminuentLeSolde()
    {
        var solde = CalculSolde.Calculer(soldeInitial: 1000m, revenus: 0m, depenses: 150m, virementsEntrants: 0m, virementsSortants: 0m);

        Assert.Equal(850m, solde);
    }

    [Fact]
    public void VirementsEntrants_AugmententLeSolde()
    {
        var solde = CalculSolde.Calculer(soldeInitial: 1000m, revenus: 0m, depenses: 0m, virementsEntrants: 300m, virementsSortants: 0m);

        Assert.Equal(1300m, solde);
    }

    [Fact]
    public void VirementsSortants_DiminuentLeSolde()
    {
        var solde = CalculSolde.Calculer(soldeInitial: 1000m, revenus: 0m, depenses: 0m, virementsEntrants: 0m, virementsSortants: 400m);

        Assert.Equal(600m, solde);
    }

    [Fact]
    public void VirementEntrantEtSortantDuMemeMontant_SAnnulent()
    {
        var solde = CalculSolde.Calculer(soldeInitial: 1000m, revenus: 0m, depenses: 0m, virementsEntrants: 250m, virementsSortants: 250m);

        Assert.Equal(1000m, solde);
    }

    [Fact]
    public void TousLesMouvements_SontCombines()
    {
        // 500 + 2000 − 1200 + 100 − 300 = 1100
        var solde = CalculSolde.Calculer(soldeInitial: 500m, revenus: 2000m, depenses: 1200m, virementsEntrants: 100m, virementsSortants: 300m);

        Assert.Equal(1100m, solde);
    }

    [Fact]
    public void Solde_PeutEtreNegatif()
    {
        // Découvert : on a dépensé plus que ce qu'on avait
        var solde = CalculSolde.Calculer(soldeInitial: 100m, revenus: 0m, depenses: 250m, virementsEntrants: 0m, virementsSortants: 0m);

        Assert.Equal(-150m, solde);
    }

    [Fact]
    public void Centimes_SansErreurDArrondi()
    {
        // Avec double, 0.1 + 0.2 donne 0.30000000000000004 ; avec decimal, c'est exact
        var solde = CalculSolde.Calculer(soldeInitial: 0.10m, revenus: 0.20m, depenses: 0m, virementsEntrants: 0m, virementsSortants: 0m);

        Assert.Equal(0.30m, solde);
    }
}
