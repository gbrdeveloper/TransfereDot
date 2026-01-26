namespace TransfereDot.Domain.Exceptions;

using System;

public sealed class ParametrosInvalidosException : ArgumentException
{
    public ParametrosInvalidosException()
        : base("Os parâmetros informados são inválidos.") { }

    public ParametrosInvalidosException(string mensagem)
        : base(mensagem) { }

    public ParametrosInvalidosException(string mensagem, string nomeParametro)
        : base(mensagem, nomeParametro) { }

    public ParametrosInvalidosException(string mensagem, Exception? innerException)
        : base(mensagem, innerException) { }

    public ParametrosInvalidosException(
        string mensagem,
        string nomeParametro,
        Exception? innerException
    )
        : base(mensagem, nomeParametro, innerException) { }
}
