using System.Net;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using TransfereDot.Application.DTOs.Requests;
using TransfereDot.Application.Interfaces;
using TransfereDot.Shared.Results;
using TransfereDot.Shared.Services;

namespace TransfereDot.Application.UseCases.Autenticacao.Resetar;

public sealed class ResetarSenhaUseCase(UserManager<IdentityUser> userManager)
    : ServiceBase,
        IResetarSenhaUseCase
{
    private readonly UserManager<IdentityUser> _userManager = userManager;

    public async Task<Result<bool>> ResetarSenhaAsync(ResetarSenhaRequestDTO request)
    {
        var usuario = await _userManager.FindByIdAsync(request.userId);

        if (usuario is null)
            return RetornarComFalha<bool>("Usuário não encontrado.", HttpStatusCode.NotFound);

        try
        {
            var tokenBytes = WebEncoders.Base64UrlDecode(request.token);
            var token = Encoding.UTF8.GetString(tokenBytes);

            var resultado = await _userManager.ResetPasswordAsync(
                usuario,
                token,
                request.novaSenha
            );
            if (!resultado.Succeeded)
            {
                var erros = string.Join("; ", resultado.Errors.Select(e => e.Description));
                if (string.IsNullOrWhiteSpace(erros))
                    erros = "Não foi possível redefinir a senha.";

                return RetornarComFalha<bool>(erros, HttpStatusCode.BadRequest);
            }

            return RetornarComSucesso(true, HttpStatusCode.OK, "Senha redefinida com sucesso.");
        }
        catch (Exception)
        {
            return RetornarComFalha<bool>(
                "Erro ao processar reset de senha.",
                HttpStatusCode.InternalServerError
            );
        }
    }
}
