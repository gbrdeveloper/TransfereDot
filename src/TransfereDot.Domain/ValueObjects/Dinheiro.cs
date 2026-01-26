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

    public decimal Saldo { get; set; }
    public string Moeda { get; set; }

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
