using System.Net;
using Microsoft.AspNetCore.Identity;
using TransfereDot.Application.DTOs.Requests;
using TransfereDot.Application.DTOs.Responses;
using TransfereDot.Application.Interfaces;
using TransfereDot.Domain.Entities;
using TransfereDot.Domain.Exceptions;
using TransfereDot.Domain.Interfaces.Repositories;
using TransfereDot.Shared.Results;

namespace TransfereDot.Application.UseCases.Autenticacao.Registrar;

public class RegistrarUsuarioUseCase(
    UserManager<IdentityUser> userManager,
    IUsuarioRepository usuarioRepository
) : IRegistrarUsuarioUseCase
{
    private readonly UserManager<IdentityUser> _userManager = userManager;
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;

    public async Task<Result<RegistrarUsuarioResponseDTO>> RegistrarAsync(
        RegistrarUsuarioRequestDTO registro
    )
    {
        try
        {
            var usuarioExistente = await _userManager.FindByEmailAsync(registro.email);

            if (usuarioExistente is not null)
                return RetornarComFalha("Email já está em uso.");

            var usuario = CriarUsuario(registro);
            var identityUser = new IdentityUser
            {
                UserName = usuario.Email.Endereco,
                Email = usuario.Email.Endereco,
            };

            var resultadoCriacao = await _userManager.CreateAsync(identityUser, registro.senha);

            if (!resultadoCriacao.Succeeded)
            {
                var erros = string.Join("; ", resultadoCriacao.Errors.Select(e => e.Description));
                if (string.IsNullOrWhiteSpace(erros))
                    erros = "Erro ao criar usuário.";

                return RetornarComFalha(erros);
            }

            var usuarioId = await _usuarioRepository.CriarAsync(usuario);

            return RetornarComSucesso(
                new RegistrarUsuarioResponseDTO(
                    usuarioId,
                    $"{usuario.Nome} {usuario.SobreNome}",
                    usuario.Email.Endereco,
                    true,
                    usuario.CriadoEm
                ),
                HttpStatusCode.Created,
                "Usuário registrado com sucesso."
            );
        }
        catch (ParametrosInvalidosException ex)
        {
            return RetornarComFalha(ex.Message);
        }
        catch (Exception)
        {
            return RetornarComFalha("Erro ao registrar usuário.");
        }
    }

    #region "Métodos Privados"
    private static Usuario CriarUsuario(RegistrarUsuarioRequestDTO registro) =>
        Usuario.Factory.Criar(
            registro.nome,
            registro.sobreNome,
            registro.logradouro,
            registro.numero,
            registro.complemento,
            registro.bairro,
            registro.cidade,
            registro.estado,
            registro.cep,
            registro.email
        );

    private static Result<RegistrarUsuarioResponseDTO> RetornarComFalha(string mensagem) =>
        Result<RegistrarUsuarioResponseDTO>.RetornarFalha(new(HttpStatusCode.BadRequest, mensagem));

    private static Result<RegistrarUsuarioResponseDTO> RetornarComSucesso(
        RegistrarUsuarioResponseDTO resposta,
        HttpStatusCode codigoHttp,
        string mensagem
    ) => Result<RegistrarUsuarioResponseDTO>.RetornarSucesso(resposta, codigoHttp, mensagem);

    #endregion
}
