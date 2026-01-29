namespace TransfereDot.Application.DTOs.Requests;

public sealed record RegistrarUsuarioRequestDTO(
    string nome,
    string sobreNome,
    string senha,
    string logradouro,
    string numero,
    string? complemento,
    string bairro,
    string cidade,
    string estado,
    string cep,
    string email
);
