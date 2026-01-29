using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using TransfereDot.Application.DTOs.Requests;
using TransfereDot.Application.Interfaces;

namespace TransfereDot.Presentation.Controllers;

[ApiVersion(1)]
[ApiExplorerSettings(GroupName = "Autenticação")]
[Route("api/v{version:apiVersion}/autenticacao")]
public sealed class AutenticacaoController : ApiBaseController
{
    /// <summary>
    /// Autentica um usuário e retorna um token JWT.
    /// </summary>
    /// <param name="login">Objeto com `email` e `senha` do usuário.</param>
    /// <param name="loginUsuarioUseCase">Caso de uso que realiza a autenticação.</param>
    /// <returns>
    ///   200 OK - `LoginUsuarioResponseDTO` (token, expiracao) em caso de sucesso.
    ///   400 Bad Request - payload inválido.
    ///   401 Unauthorized - credenciais inválidas.
    ///   404 Not Found - usuário não encontrado.
    /// </returns>
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginUsuarioRequestDTO login,
        [FromServices] ILoginUsuarioUseCase loginUsuarioUseCase
    ) => FromResult(await loginUsuarioUseCase.LoginAsync(login));

    [HttpPost("esqueceu-senha")]
    /// <summary>
    /// Envia um e-mail com o token de redefinição de senha para o endereço informado.
    /// </summary>
    /// <param name="email">Objeto contendo o e-mail do usuário.</param>
    /// <param name="esqueceuSenhaUseCase">Caso de uso que gera o token e envia o e-mail.</param>
    /// <returns>
    ///   200 OK - quando o e-mail foi enviado com sucesso;
    ///   404 Not Found - quando o e-mail não for encontrado;
    ///   outros códigos conforme falhas internas.
    /// </returns>
    public async Task<IActionResult> EsqueceuSenha(
        [FromBody] EmailRequestDTO email,
        [FromServices] IEsqueceuSenhaUseCase esqueceuSenhaUseCase
    ) => FromResult(await esqueceuSenhaUseCase.EsqueceuSenhaAsync(email.email));

    [HttpPost("resetar-senha")]
    /// <summary>
    /// Recebe token enviado pelo usuário (front) e redefine a senha.
    /// </summary>
    /// <param name="request">Objeto com `userId`, `token` (codificado em Base64Url) e `novaSenha`.</param>
    /// <param name="resetarSenhaUseCase">Caso de uso que valida token e aplica a nova senha.</param>
    /// <returns>
    ///   200 OK - senha redefinida com sucesso;
    ///   400 Bad Request - token inválido ou erros de validação;
    ///   404 Not Found - usuário não encontrado;
    ///   500 Internal Server Error - erro ao processar o reset.
    /// </returns>
    public async Task<IActionResult> ResetarSenha(
        [FromBody] ResetarSenhaRequestDTO request,
        [FromServices] IResetarSenhaUseCase resetarSenhaUseCase
    ) => FromResult(await resetarSenhaUseCase.ResetarSenhaAsync(request));

    /// <summary>
    /// Registra um novo usuário.
    /// </summary>
    /// <param name="registro">Dados do novo usuário (por exemplo: email, senha).</param>
    /// <param name="registrarUsuarioUseCase">Caso de uso que realiza o registro.</param>
    /// <returns>
    ///   200 OK - `RegistrarUsuarioResponseDTO` (id, email) em caso de sucesso.
    ///   400 Bad Request - dados inválidos ou erros de validação.
    /// </returns>
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistrarUsuarioRequestDTO registro,
        [FromServices] IRegistrarUsuarioUseCase registrarUsuarioUseCase
    ) => FromResult(await registrarUsuarioUseCase.RegistrarAsync(registro));
}
