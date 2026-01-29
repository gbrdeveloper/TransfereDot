using System.Net;
using Microsoft.Extensions.Logging;
using TransfereDot.Application.DTOs.Responses;
using TransfereDot.Application.Interfaces;
using TransfereDot.Domain.Interfaces.Repositories;
using TransfereDot.Shared.Results;

namespace TransfereDot.Application.UseCases.Carteira.Saldo;

public sealed class CreditoCarteiraUseCase(
    ICarteiraRepository carteiraRepository,
    ILogger<CreditoCarteiraUseCase> logger
) : ICreditoUsuarioUseCase
{
    private readonly ICarteiraRepository _carteiraRepository = carteiraRepository;
    private readonly ILogger<CreditoCarteiraUseCase> _logger = logger;

    public async Task<Result<CreditoCarteiraResponseDTO>> ObterCreditoCarteiraAsync(Guid carteiraId)
    {
        _logger.LogInformation("Obtendo crédito da carteira {CarteiraId}", carteiraId);

        if (
            carteiraId == Guid.Empty
            || Guid.TryParseExact(carteiraId.ToString(), "D", out _) == false
        )
        {
            _logger.LogWarning("ID da carteira inválido: {CarteiraId}", carteiraId);
            return Result<CreditoCarteiraResponseDTO>.RetornarFalha(
                new Failure(HttpStatusCode.BadRequest, "O ID da carteira é inválido.")
            );
        }

        var saldo = await _carteiraRepository.ObterSaldoAsync(carteiraId);

        if (saldo.Saldo is null)
            return Result<CreditoCarteiraResponseDTO>.RetornarFalha(
                new Failure(HttpStatusCode.NotFound, "Carteira não encontrada.")
            );

        return Result<CreditoCarteiraResponseDTO>.RetornarSucesso(
            new CreditoCarteiraResponseDTO(carteiraId, saldo.Saldo.Value, saldo.Moeda!)
        );
    }
}
