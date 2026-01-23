namespace TransfereDot.Domain.Exceptions;

public sealed class EmaiInvalidoException(string mensagem) : ArgumentException(mensagem) { }
