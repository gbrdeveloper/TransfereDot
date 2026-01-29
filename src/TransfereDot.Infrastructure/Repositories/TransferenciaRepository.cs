using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TransfereDot.Domain.Entities;
using TransfereDot.Domain.Interfaces.Repositories;
using TransfereDot.Infrastructure.Contexts;

namespace TransfereDot.Infrastructure.Repositories;

public sealed class TransferenciaRepository(
    TransfereDotDbContext context,
    ILogger<TransferenciaRepository> logger
) : ITransferenciaRepository
{
    private readonly TransfereDotDbContext _context = context;
    private readonly ILogger<TransferenciaRepository> _logger = logger;

    public async Task<bool> CriarAsync(Transferencia transferencia)
    {
        await _context.Transferencias.AddAsync(transferencia);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<List<Transferencia>> ListarPorCarteiraAsync(
        Guid carteiraId,
        DateTimeOffset? inicio,
        DateTimeOffset? fim
    )
    {
        var query = _context.Transferencias.AsQueryable();

        query = query.Where(t => t.ContaOrigemId == carteiraId || t.ContaDestinoId == carteiraId);

        if (inicio.HasValue)
            query = query.Where(t => t.DataTransacao >= inicio.Value);

        if (fim.HasValue)
            query = query.Where(t => t.DataTransacao <= fim.Value);

        var result = await query.OrderByDescending(t => t.DataTransacao).ToListAsync();
        return result;
    }
}
