namespace TransfereDot.Domain.Entities;

public sealed class Transferencia(decimal valor, Guid idContaOrigem, Guid idContaDestino) : Entity
{
    public required decimal Valor { get; init; } = valor;
    public required Guid IdContaOrigem { get; init; } = idContaOrigem;
    public required Guid IdContaDestino { get; init; } = idContaDestino;
    public required DateTimeOffset DataTransacao { get; init; } = DateTimeOffset.UtcNow;
    public bool Ativo { get; private set; } = true;
}
