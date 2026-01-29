using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using TransfereDot.Infrastructure.Interfaces;
using TransfereDot.Infrastructure.Options.Configuration;

namespace TransfereDot.Infrastructure.Services;

public sealed class EmailService(IOptions<SmtpOptions> options) : IEmailService
{
    private readonly SmtpOptions _smtpOptions = options.Value;

    public async Task EnviarEmailAsync(string destino, string assunto, string corpo)
    {
        using var client = new SmtpClient(_smtpOptions.Server, _smtpOptions.Port)
        {
            Credentials = new NetworkCredential(_smtpOptions.Username, _smtpOptions.Password),
            EnableSsl = true,
        };

        var email = new MailMessage
        {
            From = new MailAddress(_smtpOptions.SenderEmail, _smtpOptions.SenderName),
            Subject = assunto,
            Body = corpo,
            IsBodyHtml = true,
        };

        email.To.Add(destino);

        await client.SendMailAsync(email);
    }
}
