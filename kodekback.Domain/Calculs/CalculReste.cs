using kodekback.Domain.Entities.Enums;

namespace kodekback.Domain.Calculs;

public static class CalculReste
{
    public static decimal Calculer(TypeEnveloppe type, IEnumerable<MouvementMensuel> mouvements, int annee, int mois)
    {
        var moisGardes = type switch
        {
            TypeEnveloppe.Mensuelle => mouvements.Where(m => m.Annee == annee && m.Mois == mois),
            TypeEnveloppe.Cumulative => mouvements.Where(m => EstAvantOuEgal(m, annee, mois)),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Type d'enveloppe inconnu")
        };

        return moisGardes.Sum(m => m.Alloue + m.TransfertsEntrants - m.TransfertsSortants - m.Depenses);
    }

    private static bool EstAvantOuEgal(MouvementMensuel mouvement, int annee, int mois)
    {
        return mouvement.Annee < annee
            || (mouvement.Annee == annee && mouvement.Mois <= mois);
    }
}
