using TransfereDot.Application.DTOs.Requests;
using TransfereDot.Application.DTOs.Responses;
using TransfereDot.Shared.Results;

namespace TransfereDot.Application.Interfaces;

public interface ITransferenciaUseCase
{
    Task<Result<TransferenciaResponseDTO>> TransferirAsync(TransferenciaRequestDTO request);
    Task<Result<IEnumerable<TransferenciaListItemDTO>>> ListarPorCarteiraAsync(
        Guid carteiraId,
        DateTimeOffset? inicio,
        DateTimeOffset? fim
    );
}
