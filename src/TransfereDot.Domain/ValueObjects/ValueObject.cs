namespace TransfereDot.Domain.ValueObjects;

public abstract class ValueObject : IEquatable<ValueObject>
{
    public static bool operator ==(ValueObject? primeiro, ValueObject? segundo)
    {
        if (primeiro is null && segundo is null)
            return true;

        if (primeiro is null || segundo is null)
            return false;

        return primeiro.Equals(segundo);
    }

    public static bool operator !=(ValueObject? primeiro, ValueObject? segundo) =>
        !(primeiro == segundo);

    public virtual bool Equals(ValueObject? outro) => outro is not null && ValoresSaoIguais(outro);

    public override bool Equals(object? objeto) =>
        objeto is ValueObject valueObject && ValoresSaoIguais(valueObject);

    public override int GetHashCode() =>
        ObterValoresAtomicos()
            .Aggregate(
                default(int),
                (hashcode, valor) => HashCode.Combine(hashcode, valor.GetHashCode())
            );

    protected abstract IEnumerable<object> ObterValoresAtomicos();

    private bool ValoresSaoIguais(ValueObject valueObject) =>
        ObterValoresAtomicos().SequenceEqual(valueObject.ObterValoresAtomicos());
}
