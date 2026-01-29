namespace TransfereDot.Infrastructure.Options.Models;

public sealed record JwtOptions(string emissor, string auditor, string chave, int expiracaoHoras);
