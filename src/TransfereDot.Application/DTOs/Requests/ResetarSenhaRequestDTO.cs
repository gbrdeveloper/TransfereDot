namespace TransfereDot.Application.DTOs.Requests;

public sealed record ResetarSenhaRequestDTO(string userId, string token, string novaSenha);
