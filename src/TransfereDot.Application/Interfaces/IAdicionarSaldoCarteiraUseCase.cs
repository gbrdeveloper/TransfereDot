using TransfereDot.Shared.Results;

namespace TransfereDot.Application.Interfaces;

public interface IAdicionarSaldoCarteiraUseCase
{
    Task<Result<bool>> AdicionarSaldoAsync(Guid carteiraId, decimal valor);
}
