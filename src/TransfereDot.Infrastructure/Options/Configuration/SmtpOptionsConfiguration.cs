using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace TransfereDot.Infrastructure.Options.Configuration;

public sealed class SmtpOptionsConfiguration(IConfiguration configuration)
    : IConfigureOptions<SmtpOptions>
{
    private readonly IConfiguration _configuration = configuration;

    public void Configure(SmtpOptions options)
    {
        _configuration.GetSection("Smtp").Bind(options);
    }
}
