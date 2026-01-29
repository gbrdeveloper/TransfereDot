namespace TransfereDot.Application.DTOs.Requests;

public sealed record TransferenciaRequestDTO(
    Guid contaOrigemId,
    Guid contaDestinoId,
    decimal valor,
    string? descricao
);
