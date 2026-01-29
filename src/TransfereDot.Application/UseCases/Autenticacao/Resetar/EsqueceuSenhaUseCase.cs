using System.Net;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using TransfereDot.Application.Interfaces;
using TransfereDot.Infrastructure.Interfaces;
using TransfereDot.Shared.Results;
using TransfereDot.Shared.Services;

namespace TransfereDot.Application.UseCases.Autenticacao.Resetar;

public sealed class EsqueceuSenhaUseCase(
    UserManager<IdentityUser> userManager,
    IEmailService emailService
) : ServiceBase, IEsqueceuSenhaUseCase
{
    private readonly UserManager<IdentityUser> _userManager = userManager;
    private readonly IEmailService _emailService = emailService;

    public async Task<Result<bool>> EsqueceuSenhaAsync(string email)
    {
        var usuario = await _userManager.FindByEmailAsync(email);

        if (usuario is null)
            return RetornarComFalha<bool>("Email não encontrado.", HttpStatusCode.NotFound);

        var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
        var tokenBytes = Encoding.UTF8.GetBytes(token);
        var tokenCodificado = WebEncoders.Base64UrlEncode(tokenBytes);

        var assunto = "Redefinição de senha";
        var corpo = await GerarCorpoEmailResetAsync(tokenCodificado);

        await _emailService.EnviarEmailAsync(email, assunto, corpo);

        return RetornarComSucesso(true, HttpStatusCode.OK, "Email de reset enviado.");
    }

    private static async Task<string> GerarCorpoEmailResetAsync(string tokenCodificado)
    {
        var corpo = string.Empty;
        var templatePath = Path.Combine(
            AppContext.BaseDirectory,
            "Templates",
            "Email",
            "ResetSenha.html"
        );

        if (File.Exists(templatePath))
        {
            var template = await File.ReadAllTextAsync(templatePath, Encoding.UTF8);
            corpo = template.Replace("{{ResetToken}}", tokenCodificado);
        }
        else
            throw new FileNotFoundException("Template de email não encontrado.");

        return corpo;
    }
}
