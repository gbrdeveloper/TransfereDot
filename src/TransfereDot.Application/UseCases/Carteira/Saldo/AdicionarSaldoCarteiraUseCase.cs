using System.Net;
using Microsoft.Extensions.Logging;
using TransfereDot.Application.Interfaces;
using TransfereDot.Domain.Entities;
using TransfereDot.Domain.Interfaces.Repositories;
using TransfereDot.Domain.ValueObjects;
using TransfereDot.Shared.Results;

namespace TransfereDot.Application.UseCases.Carteira.Saldo;

public sealed class AdicionarSaldoCarteiraUseCase(
    ICarteiraRepository carteiraRepository,
    ILogger<AdicionarSaldoCarteiraUseCase> logger
) : IAdicionarSaldoCarteiraUseCase
{
    private readonly ICarteiraRepository _carteiraRepository = carteiraRepository;
    private readonly ILogger<AdicionarSaldoCarteiraUseCase> _logger = logger;

    public async Task<Result<bool>> AdicionarSaldoAsync(Guid carteiraId, decimal valor)
    {
        _logger.LogInformation(
            "Adicionando saldo {Valor} na carteira {CarteiraId}",
            valor,
            carteiraId
        );

        var carteira = await _carteiraRepository.ObterPorIdAsync(carteiraId);

        if (carteira is null)
        {
            _logger.LogWarning("Carteira não encontrada: {CarteiraId}", carteiraId);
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
        transferencia.RegistrarTransferenciaDeposito(carteira);

        try
        {
            await _carteiraRepository.AplicarTransferenciaAsync(transferencia, carteira, carteira);
            _logger.LogInformation(
                "Saldo adicionado com sucesso na carteira {CarteiraId}",
                carteiraId
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao aplicar transferência ao adicionar saldo na carteira {CarteiraId}",
                carteiraId
            );
            throw;
        }

        return Result<bool>.RetornarSucesso(
            true,
            HttpStatusCode.Created,
            "Saldo adicionado com sucesso."
        );
    }
}
