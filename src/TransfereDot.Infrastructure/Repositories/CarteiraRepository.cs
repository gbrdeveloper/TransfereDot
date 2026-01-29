using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TransfereDot.Domain.Entities;
using TransfereDot.Domain.Exceptions;
using TransfereDot.Domain.Interfaces.Repositories;
using TransfereDot.Infrastructure.Contexts;

namespace TransfereDot.Infrastructure.Repositories;

public sealed class CarteiraRepository(
    TransfereDotDbContext context,
    ILogger<CarteiraRepository> logger
) : ICarteiraRepository
{
    private readonly TransfereDotDbContext _context = context;
    private readonly ILogger<CarteiraRepository> _logger = logger;

    public async Task<bool> AtualizarAsync(Carteira carteira)
    {
        _context.Carteiras.Update(carteira);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Carteira?> ObterPorIdAsync(Guid carteiraId) =>
        await _context.Carteiras.FindAsync(carteiraId);

    public async Task<bool> CriarAsync(Carteira carteira)
    {
        await _context.Carteiras.AddAsync(carteira);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<(decimal? Saldo, string? Moeda)> ObterSaldoAsync(Guid carteiraId)
    {
        var resultado = await _context
            .Carteiras.Where(c => c.Id == carteiraId)
            .Select(c => new { Saldo = (decimal?)c.Saldo, Moeda = c.Dinheiro.Moeda })
            .FirstOrDefaultAsync();

        if (resultado is null)
        {
            _logger.LogWarning("Carteira não encontrada ao obter saldo: {CarteiraId}", carteiraId);
            return (null, null);
        }

        return (resultado.Saldo, resultado.Moeda);
    }

    public async Task<bool> AplicarTransferenciaAsync(
        Transferencia transferencia,
        Carteira carteiraOrigem,
        Carteira carteiraDestino
    )
    {
        using var tx = await _context.Database.BeginTransactionAsync();
        _logger.LogInformation("Iniciando transferência {TransferId}", transferencia.Id);
        try
        {
            _context.Carteiras.Update(carteiraOrigem);
            _context.Carteiras.Update(carteiraDestino);

            await _context.Transferencias.AddAsync(transferencia);

            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            _logger.LogInformation("Transferência {TransferId} confirmada", transferencia.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao aplicar transferência {TransferId}", transferencia.Id);
            await tx.RollbackAsync();
            throw;
        }
    }
}
