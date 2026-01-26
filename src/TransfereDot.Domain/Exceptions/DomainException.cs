namespace TransfereDot.Domain.Exceptions;

using System;

public abstract class DomainException : Exception
{
    protected DomainException()
        : base() { }

    protected DomainException(string mensagem)
        : base(mensagem) { }

    protected DomainException(string mensagem, Exception? innerException)
        : base(mensagem, innerException) { }
}
