using System.Net;
using Microsoft.AspNetCore.Identity;
using TransfereDot.Application.DTOs.Requests;
using TransfereDot.Application.DTOs.Responses;
using TransfereDot.Application.Interfaces;
using TransfereDot.Infrastructure.Security.Interfaces;
using TransfereDot.Infrastructure.Security.Models;
using TransfereDot.Shared.Results;
using TransfereDot.Shared.Services;

namespace TransfereDot.Application.UseCases.Autenticacao.Login;

public sealed class LoginUsuarioUseCase(
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager,
    IServiceTokenJwt serviceTokenJwt
) : ServiceBase, ILoginUsuarioUseCase
{
    private readonly UserManager<IdentityUser> _userManager = userManager;
    private readonly SignInManager<IdentityUser> _signInManager = signInManager;
    private readonly IServiceTokenJwt _serviceTokenJwt = serviceTokenJwt;

    public async Task<Result<LoginUsuarioResponseDTO>> LoginAsync(LoginUsuarioRequestDTO login)
    {
        var usuario = await _userManager.FindByEmailAsync(login.email);

        if (usuario is null)
            return Result<LoginUsuarioResponseDTO>.RetornarFalha(
                new(HttpStatusCode.BadRequest, "Usuário não encontrado.")
            );

        var validacaoSenha = await _signInManager.CheckPasswordSignInAsync(
            usuario,
            login.senha,
            false
        );

        if (!validacaoSenha.Succeeded)
            return Result<LoginUsuarioResponseDTO>.RetornarFalha(
                new(HttpStatusCode.Unauthorized, "Senha inválida.")
            );

        var token = GerarToken(login.email);

        return RetornarComSucesso(new LoginUsuarioResponseDTO(token.token, token.expiracao));
    }

    private Token GerarToken(string email) => _serviceTokenJwt.GerarTokenJwt(email);
}
