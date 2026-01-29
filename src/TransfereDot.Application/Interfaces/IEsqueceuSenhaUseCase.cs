using TransfereDot.Shared.Results;

namespace TransfereDot.Application.Interfaces;

public interface IEsqueceuSenhaUseCase
{
    Task<Result<bool>> EsqueceuSenhaAsync(string email);
}
