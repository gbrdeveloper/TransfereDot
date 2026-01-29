namespace TransfereDot.Domain.Exceptions;

using System;

public sealed class DomainException : Exception
{
    public DomainException()
        : base() { }

    public DomainException(string mensagem)
        : base(mensagem) { }

    public DomainException(string mensagem, Exception? innerException)
        : base(mensagem, innerException) { }
}
