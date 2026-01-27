using System.Net;

namespace TransfereDot.Shared.Results;

public sealed record Failure(HttpStatusCode codigoHttp, string mensagem);
