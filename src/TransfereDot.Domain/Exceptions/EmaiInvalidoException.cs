namespace TransfereDot.Domain.Exceptions;

using System;

public class EmailInvalidoException : ArgumentException
{
    public EmailInvalidoException()
        : base("O email informado é inválido.") { }

    public EmailInvalidoException(string mensagem)
        : base(mensagem) { }

    public EmailInvalidoException(string mensagem, string nomeParametro)
        : base(mensagem, nomeParametro) { }

    public EmailInvalidoException(string mensagem, Exception? innerException)
        : base(mensagem, innerException) { }

    public EmailInvalidoException(string mensagem, string nomeParametro, Exception? innerException)
        : base(mensagem, nomeParametro, innerException) { }
}
