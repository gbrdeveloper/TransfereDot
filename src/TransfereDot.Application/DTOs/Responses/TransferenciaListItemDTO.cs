namespace TransfereDot.Application.DTOs.Responses;

public sealed record TransferenciaListItemDTO(
    Guid id,
    decimal valor,
    string moeda,
    Guid contaOrigemId,
    Guid? contaDestinoId,
    DateTimeOffset dataTransacao,
    string? descricao,
    bool cancelada,
    string tipo
);
