namespace TransfereDot.Shared.Results;

public sealed record ApiResponse<T>(
    bool sucesso,
    string? mensagem = null,
    T? dados = default,
    IEnumerable<string>? erros = null
);
