using System.Net;
using Microsoft.Extensions.Logging;
using TransfereDot.Application.Interfaces;
using TransfereDot.Domain.Entities;
using TransfereDot.Domain.Interfaces.Repositories;
using TransfereDot.Domain.ValueObjects;
using TransfereDot.Shared.Results;

namespace TransfereDot.Application.UseCases.Carteira.Saldo;

public sealed class SaqueCarteiraUseCase(
    ICarteiraRepository carteiraRepository,
    ILogger<SaqueCarteiraUseCase> logger
) : ISaqueCarteiraUseCase
{
    private readonly ICarteiraRepository _carteiraRepository = carteiraRepository;
    private readonly ILogger<SaqueCarteiraUseCase> _logger = logger;

    public async Task<Result<bool>> SacarAsync(Guid carteiraId, decimal valor)
    {
        _logger.LogInformation(
            "Realizando saque {Valor} na carteira {CarteiraId}",
            valor,
            carteiraId
        );

        var carteira = await _carteiraRepository.ObterPorIdAsync(carteiraId);

        if (carteira is null)
        {
            _logger.LogWarning("Carteira não encontrada para saque: {CarteiraId}", carteiraId);
            return Result<bool>.RetornarFalha(
                new Failure(HttpStatusCode.NotFound, "Carteira não encontrada.")
            );
        }

        var transferencia = Domain.Entities.Transferencia.Factory.Criar(
            valor,
            carteira.Dinheiro.Moeda,
            carteira.UsuarioId,
            carteira.UsuarioId,
            null
        );
        transferencia.RegistrarTransferenciaSaque(carteira);

        try
        {
            await _carteiraRepository.AplicarTransferenciaAsync(transferencia, carteira, carteira);
            _logger.LogInformation(
                "Saque realizado com sucesso na carteira {CarteiraId}",
                carteiraId
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao aplicar transferência ao sacar na carteira {CarteiraId}",
                carteiraId
            );
            throw;
        }

        return Result<bool>.RetornarSucesso(
            true,
            HttpStatusCode.OK,
            "Saque realizado com sucesso."
        );
    }
}
