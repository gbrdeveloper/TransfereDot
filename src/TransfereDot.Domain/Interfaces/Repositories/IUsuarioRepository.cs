using TransfereDot.Domain.Entities;

namespace TransfereDot.Domain.Interfaces.Repositories;

public interface IUsuarioRepository
{
    Task<bool> ExistePorEmailAsync(string email);
    Task<Guid> CriarAsync(Usuario usuario);
}
