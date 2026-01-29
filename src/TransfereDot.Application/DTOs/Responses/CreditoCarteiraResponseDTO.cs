namespace TransfereDot.Application.DTOs.Responses;

public sealed record CreditoCarteiraResponseDTO(Guid id, decimal saldo, string moeda);
