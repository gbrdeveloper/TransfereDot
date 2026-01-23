namespace TransfereDot.Domain.Exceptions;

public class EnderecoInvalidoException : ArgumentException
{
    public EnderecoInvalidoException()
        : base("O endereço informado é inválido.") { }

    public EnderecoInvalidoException(string mensagem)
        : base(mensagem) { }

    public EnderecoInvalidoException(string mensagem, string nomeParametro)
        : base(mensagem, nomeParametro) { }

    public EnderecoInvalidoException(string mensagem, Exception? innerException)
        : base(mensagem, innerException) { }

    public EnderecoInvalidoException(
        string mensagem,
        string nomeParametro,
        Exception? innerException
    )
        : base(mensagem, nomeParametro, innerException) { }
}
