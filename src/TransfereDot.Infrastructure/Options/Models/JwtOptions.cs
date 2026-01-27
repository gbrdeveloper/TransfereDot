namespace TransfereDot.Infrastructure.Options.Models;

public sealed class JwtOptions
{
    public required string Emissor { get; init; }
    public required string Auditor { get; init; }
    public required string Chave { get; init; }
    public required int ExpiracaoHoras { get; init; }
}
