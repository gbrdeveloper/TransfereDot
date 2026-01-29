using TransfereDot.Application.DTOs.Requests;
using TransfereDot.Shared.Results;

namespace TransfereDot.Application.Interfaces;

public interface IResetarSenhaUseCase
{
    Task<Result<bool>> ResetarSenhaAsync(ResetarSenhaRequestDTO request);
}
