namespace kodekback.Domain.Calculs;

public static class CalculSolde
{
    public static decimal Calculer(decimal soldeInitial, decimal revenus, decimal depenses, decimal virementsEntrants, decimal virementsSortants)
    {
        return soldeInitial + revenus - depenses + virementsEntrants - virementsSortants;
    }
}
