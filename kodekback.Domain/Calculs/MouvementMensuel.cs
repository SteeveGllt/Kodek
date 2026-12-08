namespace kodekback.Domain.Calculs;

public record MouvementMensuel(
    int Annee,
    int Mois,
    decimal Alloue,
    decimal TransfertsEntrants,
    decimal TransfertsSortants,
    decimal Depenses);
