using TransfereDot.Domain.Entities;

namespace TransfereDot.Domain.Interfaces.Repositories;

public interface ICarteiraRepository
{
    Task<bool> AtualizarAsync(Carteira carteira);
    Task<Carteira?> ObterPorIdAsync(Guid carteiraId);
    Task<bool> CriarAsync(Carteira carteira);
    Task<(decimal? Saldo, string? Moeda)> ObterSaldoAsync(Guid carteiraId);
    Task<bool> AplicarTransferenciaAsync(
        Transferencia transferencia,
        Carteira carteiraOrigem,
        Carteira carteiraDestino
    );
}
