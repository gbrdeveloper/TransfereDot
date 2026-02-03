using TransfereDot.Domain.Exceptions;
using TransfereDot.Domain.ValueObjects;

namespace TransfereDot.Domain.Entities;

public sealed class Carteira : Entity
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Carteira() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    private Carteira(Guid usuarioId, Dinheiro dinheiro, string numero, string agencia)
    {
        UsuarioId = usuarioId;
        Dinheiro = dinheiro;
        Numero = numero;
        Agencia = agencia;
        Ativo = true;

        Validar(this);
    }

    public Guid UsuarioId { get; private set; }
    public Dinheiro Dinheiro { get; private set; }
    public string Numero { get; private set; }
    public string Agencia { get; private set; }
    public bool Ativo { get; private set; }

    #region "Métodos da Classe"

    public decimal Saldo => Dinheiro.Saldo;

    public void Debitar(Dinheiro valor)
    {
        if (valor == null)
            throw new ParametrosInvalidosException(nameof(valor));

        if (Dinheiro.Moeda != valor.Moeda)
            throw new ParametrosInvalidosException("As moedas devem ser iguais para débito.");

        if (Dinheiro.Saldo < valor.Saldo)
            throw new ParametrosInvalidosException("Saldo insuficiente para débito.");

        Dinheiro.Debitar(valor);
    }

    public void Creditar(Dinheiro valor)
    {
        if (valor == null)
            throw new ParametrosInvalidosException(nameof(valor));

        if (Dinheiro.Moeda != valor.Moeda)
            throw new ParametrosInvalidosException("As moedas devem ser iguais para crédito.");

        Dinheiro.Creditar(valor);
    }

    private static bool Validar(Carteira carteira)
    {
        var erros = new List<string>();

        if (
            carteira.UsuarioId == Guid.Empty
            || Guid.TryParseExact(carteira.UsuarioId.ToString(), "D", out _) == false
        )
            erros.Add("O usuário é inválido.");

        erros.AddRange(
            ValidarPropriedadeTipoString(carteira.Numero, nameof(carteira.Numero), 8, @"^\d{8}$")
        );

        erros.AddRange(
            ValidarPropriedadeTipoString(carteira.Agencia, nameof(carteira.Agencia), 4, @"^\d{4}$")
        );

        if (erros.Count > 0)
            throw new ArgumentException(
                $"A carteira possui as seguintes inconsistências: {string.Join(", ", erros)}"
            );

        return true;
    }
    #endregion


    #region "Factory da Classe"
    public static class Factory
    {
        public static Carteira Criar(
            Guid usuarioId,
            decimal dinheiro,
            string moeda,
            string numero,
            string agencia
        ) => new(usuarioId, Dinheiro.Factory.Criar(dinheiro, moeda), numero, agencia);
    }
    #endregion
}
