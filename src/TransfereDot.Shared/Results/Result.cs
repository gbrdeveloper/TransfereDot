using System.Net;

namespace TransfereDot.Shared.Results;

public sealed class Result<T>
{
    public T? Sucesso { get; private set; }
    public Failure? Falha { get; private set; }
    public HttpStatusCode CodigoHttp { get; private set; }
    public string? Mensagem { get; private set; }

    public bool EhSucesso => Falha == null;
    public bool EhFalha => !EhSucesso;

    private Result(T sucesso, HttpStatusCode codigoHttp, string? mensagem)
    {
        Sucesso = sucesso;
        CodigoHttp = codigoHttp;
        Mensagem = mensagem;
    }

    private Result(Failure falha)
    {
        Falha = falha;
        CodigoHttp = falha.codigoHttp;
        Mensagem = falha.mensagem;
    }

    public static Result<T> RetornarSucesso(
        T sucesso,
        HttpStatusCode codigoHttp = HttpStatusCode.OK,
        string? mensagem = null
    ) => new(sucesso, codigoHttp, mensagem);

    // Cria falha
    public static Result<T> RetornarFalha(Failure falha) => new(falha);
}
