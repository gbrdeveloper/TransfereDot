using System.Net;
using TransfereDot.Shared.Results;

namespace TransfereDot.Shared.Services;

public abstract class ServiceBase
{
    public static Result<T> RetornarComFalha<T>(
        string mensagem,
        HttpStatusCode codigo = HttpStatusCode.BadRequest
    ) => Result<T>.RetornarFalha(new(codigo, mensagem));

    public static Result<T> RetornarComSucesso<T>(
        T resposta,
        HttpStatusCode codigoHttp = HttpStatusCode.OK,
        string mensagem = ""
    ) => Result<T>.RetornarSucesso(resposta, codigoHttp, mensagem);
}
