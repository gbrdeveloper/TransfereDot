namespace TransfereDot.Application.DTOs.Responses;

public sealed record TransferenciaResponseDTO(
    Guid id,
    decimal valor,
    string moeda,
    DateTimeOffset dataTransacao,
    string? descricao
);
