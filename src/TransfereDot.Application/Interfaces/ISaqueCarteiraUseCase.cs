using TransfereDot.Shared.Results;

namespace TransfereDot.Application.Interfaces;

public interface ISaqueCarteiraUseCase
{
    Task<Result<bool>> SacarAsync(Guid carteiraId, decimal valor);
}
