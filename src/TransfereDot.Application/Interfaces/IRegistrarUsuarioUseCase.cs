using TransfereDot.Application.DTOs.Requests;
using TransfereDot.Application.DTOs.Responses;
using TransfereDot.Shared.Results;

namespace TransfereDot.Application.Interfaces;

public interface IRegistrarUsuarioUseCase
{
    Task<Result<RegistrarUsuarioResponseDTO>> RegistrarAsync(RegistrarUsuarioRequestDTO registro);
}
