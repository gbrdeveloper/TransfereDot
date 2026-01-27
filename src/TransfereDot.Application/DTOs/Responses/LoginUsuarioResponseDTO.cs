namespace TransfereDot.Application.DTOs.Responses;

public sealed record LoginUsuarioResponseDTO(string token, DateTime expiracao);
