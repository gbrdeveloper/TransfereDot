using TransfereDot.Domain.Exceptions;

namespace TransfereDot.Domain.ValueObjects;

public sealed class Dinheiro : ValueObject
{
    private Dinheiro(decimal saldo, string moeda)
    {
        Factory.Validar(saldo, moeda);

        Saldo = saldo;
        Moeda = moeda;
    }

    public decimal Saldo { get; private set; }
    public string Moeda { get; private set; }

    public void Debitar(decimal valor)
    {
        if (valor < 0)
            throw new ParametrosInvalidosException("O valor para débito não pode ser negativo.");

        if (Saldo < valor)
            throw new ParametrosInvalidosException("Saldo insuficiente.");

        Saldo -= valor;
    }

    public void Creditar(decimal valor)
    {
        if (valor < 0)
            throw new ParametrosInvalidosException("O valor para crédito não pode ser negativo.");

        Saldo += valor;
    }

    public void Debitar(Dinheiro outro)
    {
        if (outro == null)
            throw new ArgumentNullException(nameof(outro));

        if (Moeda != outro.Moeda)
            throw new ParametrosInvalidosException("As moedas devem ser iguais para operação.");

        Debitar(outro.Saldo);
    }

    public void Creditar(Dinheiro outro)
    {
        if (outro == null)
            throw new ArgumentNullException(nameof(outro));

        if (Moeda != outro.Moeda)
            throw new ParametrosInvalidosException("As moedas devem ser iguais para operação.");

        Creditar(outro.Saldo);
    }

    protected override IEnumerable<object> ObterValoresAtomicos()
    {
        yield return Saldo;
        yield return Moeda;
    }

    public static class Factory
    {
        public static Dinheiro Criar(decimal saldo, string moeda) => new(saldo, moeda);

        public static bool Validar(decimal saldo, string moeda)
        {
            if (saldo < 0)
                throw new ParametrosInvalidosException(
                    "O valor do dinheiro não pode ser negativo."
                );

            if (string.IsNullOrWhiteSpace(moeda))
                throw new ParametrosInvalidosException("A moeda não pode ser nula ou vazia.");

            return true;
        }
    }
}
