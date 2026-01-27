using TransfereDot.Application.DTOs.Requests;
using TransfereDot.Application.DTOs.Responses;
using TransfereDot.Shared.Results;

namespace TransfereDot.Application.Interfaces;

public interface ILoginUsuarioUseCase
{
    Task<Result<LoginUsuarioResponseDTO>> LoginAsync(LoginUsuarioRequestDTO login);
}
