using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using TransfereDot.Infrastructure.Options.Models;

namespace TransfereDot.Infrastructure.Options.Configuration;

public sealed class JwtOptionsConfiguration(IConfiguration configuration)
    : IConfigureOptions<JwtOptions>
{
    private readonly IConfiguration _configuration = configuration;

    public void Configure(JwtOptions options)
    {
        _configuration.GetSection("Jwt").Bind(options);
    }
}
