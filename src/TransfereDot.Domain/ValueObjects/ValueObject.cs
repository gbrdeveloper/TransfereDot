using System.Text.RegularExpressions;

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

    public static IReadOnlyList<string> ValidarPropriedadeTipoString(
        string? valor,
        string nomePropriedade,
        int? tamanhoMaximo = null,
        string? validacaoRegex = null
    )
    {
        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(valor))
            erros.Add($"O campo '{nomePropriedade}' é obrigatório.");

        if (valor is not null && tamanhoMaximo.HasValue && valor.Length > tamanhoMaximo.Value)
            erros.Add(
                $"O campo '{nomePropriedade}' excede o tamanho máximo permitido de {tamanhoMaximo.Value} caracteres."
            );

        if (valor is not null && validacaoRegex is not null)
        {
            var regex = new Regex(validacaoRegex);

            if (!regex.IsMatch(valor))
                erros.Add($"O campo '{nomePropriedade}' possui um formato inválido.");
        }

        return erros.AsReadOnly();
    }
}
