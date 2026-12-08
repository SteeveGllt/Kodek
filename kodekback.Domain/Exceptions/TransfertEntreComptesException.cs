namespace kodekback.Domain.Exceptions;

public class TransfertEntreComptesException : Exception
{
    public TransfertEntreComptesException()
        : base("Un transfert ne peut se faire qu'entre deux enveloppes du même compte") { }
}