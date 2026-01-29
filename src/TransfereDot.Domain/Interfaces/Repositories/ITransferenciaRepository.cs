using TransfereDot.Domain.Entities;

namespace TransfereDot.Domain.Interfaces.Repositories;

public interface ITransferenciaRepository
{
    Task<bool> CriarAsync(Transferencia transferencia);
    Task<List<Transferencia>> ListarPorCarteiraAsync(
        Guid carteiraId,
        DateTimeOffset? inicio,
        DateTimeOffset? fim
    );
}
