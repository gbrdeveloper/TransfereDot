using Microsoft.EntityFrameworkCore;
using TransfereDot.Domain.Entities;
using TransfereDot.Domain.Interfaces.Repositories;
using TransfereDot.Infrastructure.Contexts;

namespace TransfereDot.Infrastructure.Repositories;

public sealed class UsuarioRepository(TransfereDotDbContext context) : IUsuarioRepository
{
    private readonly TransfereDotDbContext _context = context;

    public async Task<bool> ExistePorEmailAsync(string email) =>
        await _context.Usuarios.Where(u => u.Email.Endereco == email).AnyAsync();

    public async Task<Guid> CriarAsync(Usuario usuario)
    {
        try
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();

            return usuario.Id;
        }
        catch
        {
            throw;
        }
    }
}
