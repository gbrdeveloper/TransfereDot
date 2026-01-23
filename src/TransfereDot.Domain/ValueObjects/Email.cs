using System.Text.RegularExpressions;
using TransfereDot.Domain.Exceptions;

namespace TransfereDot.Domain.ValueObjects;

public sealed class Email : ValueObject
{
    private Email(string endereco)
    {
        ValidarEmail(this);
        Endereco = endereco;
    }

    public string Endereco { get; private set; }

    protected override IEnumerable<object> ObterValoresAtomicos()
    {
        yield return Endereco;
    }

    public static bool ValidarEmail(string email)
    {
        string padraoRegexEmail = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        if (!Regex.IsMatch(padraoRegexEmail, email))
            throw new EmailInvalidoException();

        return true;
    }

    public static class Factory
    {
        public static Email Criar(string endereco) => new(endereco);
    }
}
