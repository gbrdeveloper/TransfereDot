namespace TransfereDot.Application.DTOs.Responses;

public sealed record RegistrarUsuarioResponseDTO(
    Guid id,
    string nomeCompleto,
    string email,
    bool ativo,
    DateTimeOffset dataCriacao
);
