namespace TransfereDot.Infrastructure.Interfaces;

public interface IEmailService
{
    Task EnviarEmailAsync(string destino, string assunto, string corpo);
}
