using Asp.Versioning;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TransfereDot.Application.DTOs.Requests;
using TransfereDot.Application.Interfaces;

namespace TransfereDot.Presentation.Controllers;

[ApiVersion(1)]
[ApiExplorerSettings(GroupName = "Autenticação")]
[Route("api/v{version:apiVersion}/autenticacao")]
public class AutenticacaoController(
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager,
    ILoginUsuarioUseCase loginUsuarioUseCase
) : ApiBaseController
{
    private readonly UserManager<IdentityUser> _userManager = userManager;
    private readonly SignInManager<IdentityUser> _signInManager = signInManager;
    private readonly ILoginUsuarioUseCase _loginUsuarioUseCase = loginUsuarioUseCase;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUsuarioRequestDTO login) =>
        FromResult(await _loginUsuarioUseCase.LoginAsync(login));

    // [HttpPost("registrar")]
    // public async Task<IActionResult> Registrar(RegistrarUsuarioRequestDTO registro)
    // {
    //     var usuario = new IdentityUser { UserName = email, Email = email };
    //     var resultado = await _userManager.CreateAsync(usuario, senha);

    //     if (resultado.Succeeded)
    //         return Ok("Usuário registrado com sucesso.");

    //     return BadRequest(resultado.Errors);
    // }
}
