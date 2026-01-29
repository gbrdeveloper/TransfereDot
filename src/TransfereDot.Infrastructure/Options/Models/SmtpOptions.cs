namespace TransfereDot.Infrastructure.Options.Configuration;

public sealed record SmtpOptions(
    string Server,
    int Port,
    string SenderName,
    string SenderEmail,
    string Username,
    string Password
);
