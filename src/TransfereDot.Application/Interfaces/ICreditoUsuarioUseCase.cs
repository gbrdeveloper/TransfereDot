using TransfereDot.Application.DTOs.Responses;
using TransfereDot.Shared.Results;

namespace TransfereDot.Application.Interfaces;

public interface ICreditoUsuarioUseCase
{
    Task<Result<CreditoCarteiraResponseDTO>> ObterCreditoCarteiraAsync(Guid carteiraId);
}
